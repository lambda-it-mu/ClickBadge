using System.Collections.Generic;
using System.IO;

sealed partial class MarkerLibrary {
    protected override void ReadShared(StringReader reader,SortedDictionary<string,MarkerStyle> result){
        ReadEntries(reader,result,true);
    }
    protected override void SaveImport(SortedDictionary<string,MarkerStyle> next,HashSet<string> targets){
        var previous=new SortedDictionary<string,MarkerStyle>(items.Comparer);
        foreach(string name in targets)previous.Add(name,items.ContainsKey(name)?items[name]:null);
        Commit(next,PushImport(previous));
    }
}

sealed partial class MarkerWindow {
    void ExchangeStyles(bool import){
        if(library==null||naming)return;
        string result=StyleExchangeWindow<MarkerStyle>.Exchange(this,library,import,SelectedName);
        if(result==null)return;
        if(import)ListStyles(SelectedName);
        hint.Text=result;
    }
}
