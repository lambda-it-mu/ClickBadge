using MarkerExchangeWindow = StyleExchangeWindow<MarkerStyle>;
using System.Windows.Forms;

sealed partial class MarkerWindow {
    void UndoImports(){
        if(library==null||!library.CanUndo||naming)return;
        string selected=SelectedName;
        bool reload=library.UndoTouches(selected)&&ValidFields&&Result.Encode()==library.Get(selected).Encode();
        int count;
        using(var dialog=new MarkerExchangeWindow(library,library.UndoPreview(),false,undoing:true)){
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
            count=dialog.Count;
        }
        ListStyles(selected);
        if(reload)LoadStyle(SelectedName==null?opening:library.Get(SelectedName));
        hint.Text=(count==1?I18n.T("Dernier import annulé."):count+I18n.T(" imports annulés."))+I18n.T(" Les sessions restent inchangées.");
    }
}
