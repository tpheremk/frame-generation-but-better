using System;
using System.IO;
using System.Management;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Ellipse=System.Windows.Shapes.Ellipse;
using Microsoft.Win32;

namespace ProfilRadeon {
internal sealed class Fenetre {
    internal const string Name="frame generation but better";
    internal readonly Window Window;
    readonly string store;
    readonly Language language;
    readonly Button french,english,install,check,restore,select,quit;
    readonly CheckBox pause;
    readonly TextBlock folder,gpu,state,info;
    readonly Dictionary<TextBlock,string> captions=new Dictionary<TextBlock,string>();
    readonly Dictionary<Control,string> tooltips=new Dictionary<Control,string>();
    readonly Brush pink,amber=new SolidColorBrush(Color.FromRgb(255,209,152)),muted;
    string config;
    bool busy;
    Target selected;
    int multiplier=Target.DefaultMultiplier;
    int? configured;
    bool syncing;

    void ShowMultiplier(int value) {
        multiplier=value;
        syncing=true;
        try {Find<RadioButton>("X"+value).IsChecked=true;}
        finally {syncing=false;}
        Caption(Find<TextBlock>("InstallLabel"),configured.HasValue?"Appliquer ×{0}":"Installer ×{0}");
        AutomationProperties.SetName(install,Find<TextBlock>("InstallLabel").Text);
        Help(check,"Vérifier ×{0}");
    }
    void ReadMultiplier(Target target) {
        configured=null;
        try {configured=target.ConfiguredMultiplier();}
        catch(IOException){}catch(UnauthorizedAccessException){}
        ShowMultiplier(configured??Target.DefaultMultiplier);
    }
    void ChangeMultiplier(int value) {
        if(syncing || busy || value==multiplier)return;
        ShowMultiplier(value);
        if(selected!=null)Status(configured==value?"Profil ×{0} configuré":"Profil sélectionné",
            configured==value?"Après une partie, vérifiez si le ×{0} est actif.":
            "Le changement prendra effet après confirmation.",pink);
    }
    string Modules() {
        return T("OptiScaler 10 préversion 1   +   MFG Unlocker 1.7.3")+"\n"+
            T("GitHub  ·  78 Mo  ·  Contrôle SHA-256  ·  Copie de secours avant modification");
    }
    void Details() {
        Prompt(T("Détails"),state.Text+"\n"+info.Text+"\n\n"+folder.Text+"\n"+gpu.Text+
            "\n\n"+T("FSR Ultra qualité")+"   ·   FSR FG ×2 → XeFG ×"+multiplier+"\n"+Modules()+
            "\n\n"+T("En cas de traînées, restaurez le profil puis réinstallez-le sans cette option."));
    }

    static object Load(string name) {
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
            return XamlReader.Load(stream);
    }
    TElement Find<TElement>(string name) where TElement:FrameworkElement {
        return (TElement)Window.FindName(name);
    }
    string T(string raw){return language.Format(raw,multiplier);}
    void Caption(TextBlock control,string raw){captions[control]=raw;control.Text=T(raw);}
    void Help(Control control,string raw){tooltips[control]=raw;control.ToolTip=T(raw);}
    void UpdateLanguage(){
        foreach(var c in captions)c.Key.Text=T(c.Value);
        foreach(var t in tooltips)t.Key.ToolTip=T(t.Value);
        foreach(Button b in new[]{french,english}){
            bool active=(b==english)==language.English;
            b.Style=(Style)Window.FindResource(active?(object)"Primary":typeof(Button));
            AutomationProperties.SetItemStatus(b,active?(language.English?"Selected":"Sélectionné"):"");
        }
        Find<Button>("Details").Content=T("Détails");
        AutomationProperties.SetName(Find<Button>("Minimize"),T("Réduire"));
        AutomationProperties.SetName(quit,T("Fermer"));
        foreach(var id in new[]{"Install","Check","Restore"})
            AutomationProperties.SetName(Find<Button>(id),Find<TextBlock>(id+"Label").Text);
        AutomationProperties.SetName(select,Find<TextBlock>("BrowseLabel").Text);
        AutomationProperties.SetName(pause,Find<TextBlock>("SwitchLabel").Text);
    }
    void Choose(bool en) {
        if(busy)return;
        bool saved=language.Choose(en);
        UpdateLanguage();
        if(!saved)Prompt(Name,T("Impossible de mémoriser la langue. Ce choix reste actif jusqu’à la fermeture du programme."));
    }

    public Fenetre(string cfg,string backupRoot,Language uiLanguage) {
        config=cfg;store=backupRoot;language=uiLanguage;
        Window=(Window)Load("Interface.xaml");
        var area=SystemParameters.WorkArea;
        double scale=Math.Min(1,Math.Min((area.Width-12)/Window.Width,(area.Height-12)/Window.Height));
        Window.Width*=scale;Window.Height*=scale;
        pink=(Brush)Window.Resources["Pink"];muted=(Brush)Window.Resources["Soft"];
        french=Find<Button>("French");english=Find<Button>("English");
        install=Find<Button>("Install");check=Find<Button>("Check");restore=Find<Button>("Restore");
        select=Find<Button>("SelectFile");quit=Find<Button>("Quit");
        pause=Find<CheckBox>("Pause");folder=Find<TextBlock>("Folder");
        gpu=Find<TextBlock>("Gpu");state=Find<TextBlock>("State");info=Find<TextBlock>("Info");
        var minimize=Find<Button>("Minimize");
        Find<Grid>("Header").MouseLeftButtonDown+=(s,e)=>Window.DragMove();
        minimize.Click+=(s,e)=>Window.WindowState=WindowState.Minimized;
        quit.Click+=(s,e)=>Window.Close();
        Help(minimize,"Réduire");Help(quit,"Fermer");
        french.Click+=(s,e)=>Choose(false);english.Click+=(s,e)=>Choose(true);
        Caption(gpu,"Profil expérimental");
        Caption(Find<TextBlock>("VramWarning"),"Les cartes avec 8 Go de VRAM ou moins ne sont pas encore prises en charge.");
        Caption(Find<TextBlock>("Heading"),"Multiplicateur");
        for(int i=2;i<=6;i++){
            int choice=i;
            var button=Find<RadioButton>("X"+choice);
            button.Checked+=(s,e)=>ChangeMultiplier(choice);
        }
        Caption(Find<TextBlock>("FolderLabel"),"Dossier de Vodka RDNA");
        Caption(Find<TextBlock>("BrowseLabel"),"Parcourir");
        Help(select,"Choisir le fichier launcher-config.json du lanceur RDNA.");
        select.Click+=(s,e)=>Browse();
        Caption(Find<TextBlock>("SwitchLabel"),"Garder la génération active à grande vitesse");
        Help(pause,"Coché = LARP_FG_PAUSE_SPEED à 0. Décoché = réglage actuel conservé.");
        Caption(Find<TextBlock>("CheckLabel"),"Vérifier");
        Caption(Find<TextBlock>("RestoreLabel"),"Restaurer");

        Help(restore,"Annuler la dernière installation faite par cet outil.");
        install.Click+=(s,e)=>Run(0);check.Click+=(s,e)=>Run(1);restore.Click+=(s,e)=>Run(2);
        Find<Button>("Details").Click+=(s,e)=>Details();
        Window.Closing+=(s,e)=>{if(busy)e.Cancel=true;};
        Window.Loaded+=(s,e)=>Hardware();
        Detect();UpdateLanguage();
    }
    void Hardware(){
        Task.Run(delegate {
            try {
                var names=new List<string>();
                using(var query=new ManagementObjectSearcher("SELECT Name FROM Win32_VideoController"))
                using(var result=query.Get())foreach(ManagementBaseObject item in result) {
                    using(item){var n=Convert.ToString(item["Name"]);if(!String.IsNullOrEmpty(n))names.Add(n);}
                }
                if(names.Count==0)return;
                string name=names.Find(n=>n.IndexOf("Radeon RX",StringComparison.OrdinalIgnoreCase)>=0)
                   ?? names.Find(n=>n.IndexOf("Radeon",StringComparison.OrdinalIgnoreCase)>=0) ?? names[0];
                Window.Dispatcher.BeginInvoke((Action)delegate{captions.Remove(gpu);gpu.Text=name;gpu.ToolTip=String.Join("\n",names);});
            }catch{}
        });
    }
    void Status(string title,string message,Brush color) {
        Find<Ellipse>("Signal").Fill=state.Foreground=color;
        Caption(state,title);Caption(info,message);
    }
    void Buttons(bool running) {
        busy=running;
        Find<FrameworkElement>("Factors").IsEnabled=!busy;
        Find<ProgressBar>("ProgressLine").Visibility=busy?Visibility.Visible:Visibility.Collapsed;
        french.IsEnabled=english.IsEnabled=select.IsEnabled=pause.IsEnabled=quit.IsEnabled=!busy;
        install.IsEnabled=check.IsEnabled=!busy && selected!=null;
        restore.IsEnabled=!busy && selected!=null && new Engine(selected,null).Last()!=null;
    }
    void Detect(){
        selected=null;
        try {
            var t=new Target(config,store);
            captions.Remove(folder);folder.Text=t.Dir;folder.ToolTip=t.Dir+"\n"+t.Config;
            ReadMultiplier(t);
            bool previous=new Engine(t,null).Last()!=null;
            Status(configured.HasValue?"Profil ×{0} configuré":previous?"COPIE DE SECOURS DISPONIBLE":"PRÊT À INSTALLER",
                "Mode solo hors ligne uniquement. Fermez le jeu et le lanceur.",pink);
            selected=t;
        }catch(Exception ex) {
            configured=null;ShowMultiplier(multiplier);
            Caption(folder,"Profil RDNA à vérifier");folder.ToolTip=config;
            Status("DÉTECTION",ex.Message,amber);
        }
        Buttons(false);
    }
    void Browse(){
        var dialog=new OpenFileDialog();
        dialog.Title=T("Choisir le fichier launcher-config.json de Vodka RDNA");
        dialog.Filter=T("Configuration Vodka RDNA|launcher-config.json");
        dialog.FileName=Target.AppKey;dialog.RestoreDirectory=true;
        string start=Path.GetDirectoryName(config);
        dialog.InitialDirectory=Directory.Exists(start)?start:Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        if(dialog.ShowDialog(Window)==true){config=dialog.FileName;Detect();}
    }
    void Progress(string message) {
        Window.Dispatcher.BeginInvoke((Action)delegate{if(busy)Status("EN COURS",message,muted);});
    }
    bool Prompt(string title,string body,string action=null) {
        var dialog=new Window {
            Owner=Window,Title=title,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,
            ShowInTaskbar=false,WindowStartupLocation=WindowStartupLocation.CenterOwner,
            Width=Math.Min(534,SystemParameters.WorkArea.Width-18),SizeToContent=SizeToContent.Height,
            Background=Window.Background,Foreground=Window.Foreground,FontSize=14
        };
        var stack=new StackPanel();
        dialog.Content=new Border {Background=Window.Background,BorderBrush=(Brush)Window.Resources["Line"],BorderThickness=new Thickness(1),
            Padding=new Thickness(24,18,24,21),Child=stack};
        var heading=new TextBlock {Text=title,Style=(Style)Window.Resources["Title"],FontSize=29,
            TextWrapping=TextWrapping.Wrap,Foreground=pink};
        heading.MouseLeftButtonDown+=(s,e)=>dialog.DragMove();
        stack.Children.Add(heading);
        stack.Children.Add(new ScrollViewer {MaxHeight=Math.Max(90,SystemParameters.WorkArea.Height-200),
            Margin=new Thickness(0,12,0,20),VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
            Content=new TextBlock{Text=body,TextWrapping=TextWrapping.Wrap,LineHeight=21}});
        var actions=new StackPanel {Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
        stack.Children.Add(actions);
        var cancel=new Button {Content=T(action==null?"Fermer":"Annuler"),IsCancel=true,Width=121,Height=44,
            Style=(Style)Window.Resources[typeof(Button)]};
        actions.Children.Add(cancel);
        if(action!=null) {
            var ok=new Button{Content=T(action),Width=145,Height=44,Margin=new Thickness(10,0,0,0),Style=(Style)Window.Resources["Primary"]};
            ok.Click+=(s,e)=>dialog.DialogResult=true;
            actions.Children.Add(ok);
        }
        dialog.Loaded+=(s,e)=>cancel.Focus();
        return dialog.ShowDialog()==true;
    }
    bool Confirm(string title,string body,bool undo) {
        if(!undo)body+="\n\n"+T("Profil expérimental réservé au mode solo hors ligne. Fermez le jeu et le lanceur. Des artefacts ou des plantages sont possibles.");
        return Prompt(T(title),body,undo?"Restaurer":configured.HasValue?"Appliquer":"Installer");
    }
    async void Run(int action) {
        if(busy||selected==null)return;
        try {
            Target current=new Target(config,store);
            if(!Util.Same(current.Dir,selected.Dir)||!Util.Same(current.Settings,selected.Settings)){
                Detect();Status("PROFIL MODIFIÉ","Le dossier actif a changé. Vérifiez le chemin affiché et choisissez de nouveau votre action.",amber);return;
            }
            if(action==2 && !Confirm("Restaurer le profil",T("Revenir à la configuration précédant la dernière installation ?\n\nLes fichiers ajoutés seront retirés et les fichiers remplacés seront restaurés. Les copies de secours seront conservées."),true))return;
            if(action==0){
                string text=T("Utiliser OptiScaler et MFG Unlocker dans ce dossier ?")+"\n"+current.Dir+
                  T("\n\nLe profil règle l’image sur FSR Ultra qualité et utilise FSR ×2 pour alimenter XeFG ×{0}. Le module MFG de Vodka sera désactivé s’il est actif.")+
                  (pause.IsChecked==true?T(" La pause automatique à grande vitesse sera désactivée."):"")+
                  T("\n\nUne copie de secours sera créée avant les changements. L’outil ne lancera pas le jeu.");
                text+="\n\n"+T("Si nécessaire, le setup télécharge les modules depuis GitHub et vérifie leur empreinte SHA-256.");
                if(!Confirm("Configurer XeFG ×{0}",text,false))return;
            }
            Buttons(true);Status("EN COURS","Préparation…",muted);
            bool continuous=pause.IsChecked==true;
            int factor=multiplier;
            var engine=new Engine(current,Progress);
            string result=await Task.Run(()=>action==0?engine.Install(continuous,AppDomain.CurrentDomain.BaseDirectory,factor):action==1?engine.Verify(factor):engine.Restore());
            bool ok=action!=1 || engine.Verified;
            if(action==2)ReadMultiplier(current);
            if(action==0){configured=factor;ShowMultiplier(factor);}
            Status(action==0?"Profil ×{0} configuré":action==2?"RESTAURATION":ok?"VÉRIFICATION":"À VÉRIFIER",result,ok?pink:amber);
        }catch(Exception ex) {
            string message=ex.Message;
            if(ex is System.Net.WebException)message="Téléchargement impossible. Vérifiez Internet ou utilisez les archives locales indiquées dans le guide.\n"+message;
            if(ex is PathTooLongException)message="Chemin trop long pour Windows. Choisissez un dossier RDNA plus court depuis le lanceur et réessayez.";
            Status("OPÉRATION INTERROMPUE",message,amber);
            Prompt(state.Text,T(message));
        }finally{
            try{Buttons(false);}catch{restore.IsEnabled=false;}
        }
    }
}
internal static class Programme {
    [STAThread] public static void Main(){
        var app=new Application();
        string data=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"VodkaRDNA-X4");
        var language=new Language(data);
        bool first;
        using(var guard=new Mutex(true,@"Local\ProfilRadeon-RDNA-X4-Setup-10",out first)) {
            if(!first){MessageBox.Show(language.T("Le programme est déjà ouvert."),Fenetre.Name);return;}
            try{
                app.Run(new Fenetre(Target.DefaultConfig,Path.Combine(data,"Sauvegardes"),language).Window);
            } catch(Exception ex){MessageBox.Show(language.T(ex.Message),Fenetre.Name,MessageBoxButton.OK,MessageBoxImage.Error);}
        }
    }
}
}
