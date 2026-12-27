using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Automation;
using System.Threading.Tasks;
using System.Linq;

partial class Target {
    delegate bool Each(IntPtr h,IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumWindows(Each e,IntPtr l);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr h,StringBuilder name,int n);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint id);
    [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h,int kind);
    [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point pt);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out Rect r);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h,int key,out Rect r,int size);
    [DllImport("dwmapi.dll",EntryPoint="DwmGetWindowAttribute")] static extern int DwmFlag(IntPtr h,int key,out int flag,int size);
    [StructLayout(LayoutKind.Sequential)] struct Rect {
        public int l,t,r,b;
        public Rectangle Bounds { get {return Rectangle.FromLTRB(l,t,r,b);} }
    }
    public IntPtr Handle;
    internal string ProcessKey;
    uint pid;
    string title;
    public override string ToString(){return title;}
    internal static Target Demo(IntPtr hwnd){
        uint id; GetWindowThreadProcessId(hwnd,out id);
        using(var process=Process.GetProcessById((int)id))
            return new Target{Handle=hwnd,pid=id,title=I18n.T("Démonstration   •   Fenêtre de test"),ProcessKey=SourceLink.App(process.ProcessName)};
    }
    public static IEnumerable<Target> List(){
        var list=new List<Target>();
        int self=Process.GetCurrentProcess().Id;
        EnumWindows((h,l)=>{
            uint id; int cloaked;
            GetWindowThreadProcessId(h,out id);
            if(!IsWindowVisible(h)||id==self||(DwmFlag(h,14,out cloaked,4)==0 && cloaked!=0))return true;
            var text=new StringBuilder(512);
            if(GetWindowText(h,text,512)==0)return true;
            string name;
            try {using(var p=Process.GetProcessById((int)id)) name=p.ProcessName;}
            catch {name="Application";}
            if(name=="ShellExperienceHost"||text.ToString()=="Program Manager")return true;
            list.Add(new Target{Handle=h,pid=id,title=name+"   •   "+text,ProcessKey=name=="Application"?null:SourceLink.App(name)});
            return true;
        },IntPtr.Zero);
        return list;
    }
    public bool Active { get {
        var foreground=GetForegroundWindow();
        return !Minimized&&(foreground==Handle||Hosted&&foreground!=IntPtr.Zero&&GetAncestor(foreground,2)==Handle);
    } }
    internal bool Minimized {get{return IsIconic(Handle);}}
    internal bool Hosted {get{return ProcessKey=="app:applicationframehost.exe"||ProcessKey=="app:systemsettings.exe";}}
    internal bool Explorer {get{return ProcessKey=="app:explorer.exe";}}
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]
    static extern IntPtr FindWindowEx(IntPtr parent,IntPtr after,string className,string title);
    internal IntPtr FrontPane(){
        var pane=FindWindowEx(Handle,IntPtr.Zero,"ShellTabWindowClass",null);
        uint process;
        if(pane==IntPtr.Zero||!IsWindowVisible(pane)||GetWindowThreadProcessId(pane,out process)==0||process!=pid)
            throw new Exception(I18n.T("Onglet de l’Explorateur indisponible. Refaites l’aperçu."));
        return pane;
    }
    internal bool NotepadPlus {get{return ProcessKey=="app:notepad++.exe";}}
    internal bool Terminal {get{return ProcessKey=="app:windowsterminal.exe"||ProcessKey=="app:windowsterminalpreview.exe";}}
    public bool UnderPointer(Point p){
        var root=GetAncestor(WindowFromPoint(p),2);
        return root==Handle||IsTargetMenu(root);
    }
    public void Check(bool allowMinimized=false){
        uint now; GetWindowThreadProcessId(Handle,out now);
        if(now!=pid || !IsWindowVisible(Handle))throw new Exception(I18n.T("Fenêtre fermée ou indisponible. Actualisez la liste."));
        if(!allowMinimized&&Minimized)throw new Exception(I18n.T("Restaurez la fenêtre avant la capture."));
    }
    internal Rectangle WindowBounds(){
        Rect r;
        if(DwmGetWindowAttribute(Handle,9,out r,16)==0||GetWindowRect(Handle,out r))return r.Bounds;
        throw new Exception(I18n.T("Fenêtre indisponible. Actualisez la liste."));
    }
    public Rectangle Bounds(Size size) {
        Rect r;
        if(DwmGetWindowAttribute(Handle,9,out r,16)==0 && r.Bounds.Size==size) return r.Bounds;
        if(GetWindowRect(Handle,out r) && r.Bounds.Size==size) return r.Bounds;
        throw new FrameChangedException();
    }
}

// Browser chrome only. Never descend into document content or inspect arbitrary edit values.
static class BrowserSite {
    internal static bool Supported(string key){
        return new[]{"app:chrome.exe","app:msedge.exe","app:firefox.exe","app:brave.exe","app:vivaldi.exe","app:opera.exe"}.Contains(key);
    }
    static string Value(AutomationElement e){
        object pattern;
        if(!e.TryGetCurrentPattern(ValuePattern.Pattern,out pattern))return null;
        return ((ValuePattern)pattern).Current.Value;
    }
    static bool Address(AutomationElement e){
        var id=e.Current.AutomationId;
        var cls=e.Current.ClassName;
        if(id=="urlbar-input"||id=="addressEditBox"||cls=="Chrome_OmniboxView"||cls=="OmniboxViewViews")return true;
        string name=e.Current.Name.ToLowerInvariant();
        return name=="address and search bar"||name=="address bar"||name=="barre d’adresse et de recherche"||
            name=="barre d'adresse et de recherche"||name=="barre d’adresses et de recherche"||name=="barre d'adresses et de recherche";
    }
    internal static string Read(IntPtr handle){
        try{
            var q=new Queue<AutomationElement>();
            q.Enqueue(AutomationElement.FromHandle(handle));
            var walk=TreeWalker.ControlViewWalker;
            int seen=0,docs=0,addresses=0;
            string document=null,address=null;
            var elapsed=Stopwatch.StartNew();
            while(q.Count>0){
                var parent=q.Dequeue();
                for(var e=walk.GetFirstChild(parent);e!=null;e=walk.GetNextSibling(e)){
                    if(++seen>1300||elapsed.ElapsedMilliseconds>1800)return null;
                    var type=e.Current.ControlType;
                    if(type==ControlType.Document){
                        if(e.Current.IsOffscreen)continue;
                        var box=e.Current.BoundingRectangle;
                        if(box.IsEmpty||box.Width<60||box.Height<40)continue;
                        if(++docs>1)return null;
                        string url=Value(e);
                        if(!String.IsNullOrEmpty(url)&&(url.StartsWith("https://",StringComparison.OrdinalIgnoreCase)||
                            url.StartsWith("http://",StringComparison.OrdinalIgnoreCase)))document=SourceLink.Site(url);
                    }else if(type==ControlType.Edit){
                        if(e.Current.IsOffscreen||e.Current.IsPassword||!Address(e))continue;
                        if(++addresses>1||e.Current.HasKeyboardFocus)return null;
                        address=SourceLink.Site(Value(e));
                    }else if(type!=ControlType.Button&&type!=ControlType.TabItem&&type!=ControlType.MenuBar&&type!=ControlType.Menu&&
                        type!=ControlType.List&&type!=ControlType.Tree&&type!=ControlType.Text&&type!=ControlType.Hyperlink)q.Enqueue(e);
                }
            }
            if(document!=null&&address!=null&&document!=address)return null;
            return document??address;
        }catch(Exception){return null;}
    }
}

// Read only selected tab identity and document bounds. Do not enter page content.
class TabScope {
    readonly Target target;
    AutomationElement tab,content;
    int[] id,contentId;
    string fileTab;
    internal TabScope(Target target){this.target=target;}
    internal static bool ContentClass(bool terminal,string name){
        return name==(terminal?"TermControl":"Scintilla");
    }
    static string TabName(AutomationElement item){
        return (item.Current.Name??"").TrimStart('*',' ');
    }
    static Rectangle VisibleRect(AutomationElement e){
        var box=e.Current.BoundingRectangle;
        if(e.Current.IsOffscreen||box.IsEmpty||box.Width<60||box.Height<40)return Rectangle.Empty;
        return Rectangle.FromLTRB((int)Math.Ceiling(box.Left),(int)Math.Ceiling(box.Top),(int)Math.Floor(box.Right),(int)Math.Floor(box.Bottom));
    }
    // Explorer reports inactive panes as visible. Pin both the selected tab and
    // the front shell pane. Only walk direct children, never the folder items.
    IntPtr explorerPane;
    static AutomationElement Child(AutomationElement parent,AutomationProperty property,object value){
        var matches=parent.FindAll(TreeScope.Children,new PropertyCondition(property,value));
        if(matches.Count!=1)throw new Exception(I18n.T("Zone de l’Explorateur non identifiable. Ouvrez un dossier standard ou choisissez Fenêtre entière."));
        return matches[0];
    }
    Rectangle InspectExplorer(AutomationElement root,bool initial){
        var cls=AutomationElement.ClassNameProperty;
        var bridge=Child(root,cls,"Microsoft.UI.Content.DesktopChildSiteBridge");
        var input=Child(bridge,cls,"InputSiteWindowClass");
        var strip=Child(input,AutomationElement.AutomationIdProperty,"TabView");
        var list=Child(strip,AutomationElement.AutomationIdProperty,"TabListView");
        var items=list.FindAll(TreeScope.Children,new PropertyCondition(AutomationElement.ControlTypeProperty,ControlType.TabItem));
        var selected=items.Cast<AutomationElement>().Where(Selected).ToArray();
        if(selected.Length!=1||selected[0].Current.IsOffscreen)
            throw new Exception(I18n.T("Affichez l’onglet à capturer dans l’Explorateur et refaites l’aperçu."));
        if(initial){
            tab=selected[0];id=tab.GetRuntimeId();
            explorerPane=target.FrontPane();
        }
        Verify();
        if(!id.SequenceEqual(selected[0].GetRuntimeId()))throw new Exception(I18n.T("L’onglet de l’Explorateur a changé."));
        var pane=AutomationElement.FromHandle(explorerPane);
        var view=Child(pane,cls,"DUIViewWndClassName");
        var files=Child(view,cls,"DUIListView");
        var bounds=VisibleRect(files);
        if(bounds.IsEmpty||!VisibleRect(pane).Contains(bounds)||files.Current.AutomationId!="listview")
            throw new Exception(I18n.T("Liste de fichiers indisponible. Refaites l’aperçu."));
        Verify();
        return bounds;
    }
    Rectangle InspectApplication(AutomationElement root,bool initial){
        var tabs=new List<AutomationElement>();
        var views=new List<AutomationElement>();
        var walker=TreeWalker.ControlViewWalker;
        var q=new Queue<AutomationElement>();
        q.Enqueue(root);
        int count=0;
        while(q.Count>0){
            var parent=q.Dequeue();
            for(var e=walker.GetFirstChild(parent);e!=null;e=walker.GetNextSibling(e)){
                if(++count>1300)throw new Exception(I18n.T("Trop de contrôles. Isolez l’onglet dans une fenêtre."));
                var c=e.Current;
                var type=c.ControlType;
                if(ContentClass(target.Terminal,c.ClassName)){
                    if(!VisibleRect(e).IsEmpty)views.Add(e);
                    continue; // never inspect text, lines or descendants of the editing surface
                }
                if(type==ControlType.TabItem||target.Terminal&&c.ClassName=="TabViewItem"){
                    if(Selected(e)&&!c.IsOffscreen){
                        tabs.Add(e);
                        if(target.Terminal)q.Enqueue(e);
                    }
                    continue;
                }
                if(type!=ControlType.MenuBar&&type!=ControlType.Menu&&(target.Terminal||type!=ControlType.ToolBar)&&type!=ControlType.Button
                    &&type!=ControlType.Edit&&type!=ControlType.Document&&type!=ControlType.Text&&type!=ControlType.StatusBar)
                    q.Enqueue(e);
            }
        }
        if(tabs.Count!=1||views.Count!=1)
            throw new Exception(I18n.T("Affichez la barre d’onglets avec une seule zone de contenu visible, ou choisissez Fenêtre entière."));
        if(initial){
            tab=tabs[0];id=tab.GetRuntimeId();
            content=views[0];contentId=content.GetRuntimeId();
            if(target.NotepadPlus)fileTab=TabName(tab);
        }
        if(!id.SequenceEqual(tabs[0].GetRuntimeId())||!contentId.SequenceEqual(views[0].GetRuntimeId()))
            throw new Exception(I18n.T("L’onglet ou la zone de contenu a changé. Refaites l’aperçu."));
        Verify();
        var result=VisibleRect(views[0]);
        if(result.IsEmpty)throw new Exception(I18n.T("Zone de contenu indisponible."));
        return result;
    }
    static bool Selected(AutomationElement e) {
        object pattern;
        return e.TryGetCurrentPattern(SelectionItemPattern.Pattern,out pattern)
            && ((SelectionItemPattern)pattern).Current.IsSelected;
    }
    public void Verify(){
        if(tab==null || !Selected(tab) || !id.SequenceEqual(tab.GetRuntimeId())
                ||content!=null&&(content.Current.IsOffscreen||!contentId.SequenceEqual(content.GetRuntimeId()))
                ||target.Explorer&&target.FrontPane()!=explorerPane
                ||target.NotepadPlus&&fileTab!=TabName(tab))
            throw new Exception(I18n.T("Onglet différent. Revenez sur l’onglet initial et reprenez la session."));
    }
    public Rectangle Inspect(IntPtr hwnd,bool initial){
        if(!initial) Verify();
        var root=AutomationElement.FromHandle(hwnd);
        if(target.Explorer)return InspectExplorer(root,initial);
        if(target.NotepadPlus||target.Terminal)return InspectApplication(root,initial);
        var q=new Queue<AutomationElement>();
        q.Enqueue(root);
        var walker=TreeWalker.ControlViewWalker;
        var docs=new List<Rectangle>();
        var panes=new List<Rectangle>();
        var tabs=new List<AutomationElement>();
        int count=0;
        while(q.Count>0){
            var parent=q.Dequeue();
            for(var e=walker.GetFirstChild(parent);e!=null;e=walker.GetNextSibling(e)){
                if(++count>1300) throw new Exception(I18n.T("Structure du navigateur trop complexe. Isolez l’onglet dans une fenêtre."));
                var type=e.Current.ControlType;
                if(type==ControlType.Pane && (e.Current.ClassName=="Chrome_WidgetWin_1" || e.Current.ClassName=="View") && !e.Current.IsOffscreen && parent.Current.ClassName=="MultiContentsView"){
                    var box=e.Current.BoundingRectangle;
                    if(!box.IsEmpty && box.Width>60 && box.Height>40)
                        panes.Add(Rectangle.FromLTRB((int)box.Left,(int)box.Top,(int)box.Right,(int)box.Bottom));
                }
                if(type==ControlType.Document){
                    var rect=e.Current.BoundingRectangle;
                    if(!e.Current.IsOffscreen && !rect.IsEmpty && rect.Width>60 && rect.Height>40)
                        docs.Add(Rectangle.FromLTRB((int)Math.Ceiling(rect.Left),(int)Math.Ceiling(rect.Top),(int)Math.Floor(rect.Right),(int)Math.Floor(rect.Bottom)));
                } else if(type==ControlType.TabItem) {
                    if(Selected(e)) tabs.Add(e);
                } else if((type!=ControlType.ToolBar || e.Current.ClassName=="") && type!=ControlType.Button && type!=ControlType.MenuBar && type!=ControlType.Menu && type!=ControlType.List && type!=ControlType.Tree && type!=ControlType.Edit)
                    q.Enqueue(e);
            }
        }
        if(docs.Count==0 && panes.Count==1)docs=panes;
        if(tabs.Count!=1 || docs.Count!=1 || panes.Count>1)
            throw new Exception(I18n.T("Onglet ou page non identifiable. Fermez les panneaux latéraux ou détachez l’onglet en fenêtre."));
        if(initial){tab=tabs[0]; id=tab.GetRuntimeId();}
        if(!id.SequenceEqual(tabs[0].GetRuntimeId()))throw new Exception(I18n.T("L’onglet actif a changé."));
        Verify();
        return docs[0];
    }
}
