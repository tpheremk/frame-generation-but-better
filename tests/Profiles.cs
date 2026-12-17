using System;
using System.IO;
using System.Collections.Generic;
using ProfilRadeon;

internal class Profiles {
    static void Check(bool ok,string label) {
        if(!ok)throw new Exception(label);
    }
    static void Session(string log,string exe,int factor) {
        Directory.CreateDirectory(Path.GetDirectoryName(log));
        long stamp=(long)(DateTime.UtcNow-new DateTime(1970,1,1)).TotalSeconds;
        Util.Write(log,"SESSION START (unix="+stamp+")\n[launcher] Play "+exe+
            "\nLoadAsiPlugins Loaded: MFGUnlocker.asi\nXeFG_Dx12::Activate SetEnabled: true RESULT_SUCCESS"+
            "\nXeFG_Dx12::Update Interpolation count changed 0 -> "+(factor-1)+"\n");
    }
    static void Cases(string root){
        string log=Path.Combine(root,"fixture.log"),exe=Path.Combine(root,"vodka.exe");
        var language=new Language(root);
        Check(language.Choose(true),"English");
        for(int n=2;n<=6;n++){
            string before="[XeFG]\nInterpolationCount=auto ; note\n[Other]\nInterpolationCount=11\n";
            string updated=Target.Profile(before,true,n);
            var ini=new Ini(updated);
            Check(ini.Get("XeFG","InterpolationCount")==""+(n-1),"XeFG");
            Check(ini.Get("XeFG","DynamicMFG")=="false","fixed count");
            Check(ini.Get("Other","InterpolationCount")=="11" && updated.Contains("; note"),"preserve");
            Check(new Ini(Target.Profile("",false,n)).Get("picture","frame_generation")=="2x","FSR input");
            Check(Target.Profile(updated,true,n)==updated,"idempotence");
            string restored=Target.Merge(Package.Ini,before,updated,updated.Replace("=11","=42"));
            Check(restored.Contains("=42") && restored.Contains("=auto ; note"),"merge");
            for(int actual=2;actual<=6;actual++){
                Session(log,exe,actual);
                bool ok;
                string result=Engine.CheckLog(log,0,exe,n,out ok);
                Check(ok==(actual==n),"log "+n+" vs "+actual);
                string report=language.Format(result,n);
                Check(report.StartsWith("Session on ") && !report.Contains("{0}"),"translated result");
                Check(report.Contains("×"+actual) && !report.Contains("détecté"),"translated multiplier");
                Check(language.Format("Installer ×{0}",n)=="Install ×"+n,"translated button");
            }
            Console.WriteLine("Passed x"+n);
        }
        foreach(int n in new[]{-1,0,1,7,100}){
            try {Target.Profile("",true,n);throw new Exception("Invalid multiplier accepted");}
            catch(ArgumentOutOfRangeException){}
        }
    }
    static void Integration(string root,string packages) {
        foreach(var p in new[]{Package.Opti,Package.Mfg})
            Check(File.Exists(Path.Combine(packages,p.Name)),"Local package required: "+p.Name);
        string game=Path.Combine(root,"game"), data=Path.Combine(root,"data");
        string exe=Util.Output(game,"vodka.exe");
        Util.Write(exe,"");
        Util.Write(Util.Output(game,"vodka-launcher.exe"),"");
        Util.Write(Util.Output(game,"README.md"),"# vodka-rdna");
        foreach(var part in new[]{"loader","framegeneration","upscaler"})
            Util.Write(Util.Output(game,@"fsr\amd_fidelityfx_"+part+"_dx12.dll"),"");
        string settings=Util.Output(data,@"7952987A\settings.ini");
        string config=Path.Combine(root,Target.AppKey);
        Util.Write(settings,"[picture]\nupscaler=old\nvolume=25\n");
        Util.Write(config,Util.Json(new {paths=new {larpExe=exe,dataDir=data},launch=new {useMfgUnlocker=true}}));
        var t=new Target(config,Path.Combine(root,"history"));
        int factor=2;
        var ui=new Language(root);
        var engine=new Engine(t,message=>Console.WriteLine(ui.Format(message,factor)));
        string initial=Util.Hash(settings),launcher=Util.Hash(config);
        Check(!t.ConfiguredMultiplier().HasValue,"fresh");
        for(int n=2;n<=6;n++){
            factor=n;
            engine.Install(true,packages,n);
            Check(t.ConfiguredMultiplier()==n,"reread");
            Session(t.Log,exe,n);
            Console.WriteLine(ui.Format(engine.Verify(n),n));
            Check(engine.Verified,"verify x"+n);
            engine.Verify(n==6?2:n+1);
            Check(!engine.Verified,"mismatch");
        }
        for(int n=6;n>=2;n--){
            engine.Restore();
            Check(t.ConfiguredMultiplier()==(n>2?(int?)(n-1):null),"restore x"+n);
        }
        Check(engine.Last()==null && Util.Hash(settings)==initial && Util.Hash(config)==launcher,"original files");
        foreach(var key in Package.Files.Keys)Check(!File.Exists(t.Resolve(key)),"leftover "+key);
        Console.WriteLine("All five installations and restorations passed.");
    }
    public static int Main(string[] args) {
        string tmp=Path.GetTempPath(),root=Path.Combine(tmp,"RDNA-X4-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try {
            Cases(root);
            if(args.Length==1)Integration(root,Path.GetFullPath(args[0]));
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
        finally {Util.CleanTemp(root,tmp);}
    }
}
