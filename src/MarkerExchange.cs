using System;

sealed partial class MarkerWindow {
    void ExchangeStyles(bool import){
        if(library==null||naming)return;
        string result=StyleExchangeWindow<MarkerStyle>.Exchange(this,library,import,SelectedName);
        if(result==null)return;
        if(import)ListStyles(SelectedName);
        hint.Text=result;
    }
}
