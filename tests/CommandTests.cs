using System;
using System.IO;
using System.Threading;
using System.Reflection;
partial class VRMouse {
 static void Log(string s){Console.WriteLine(s);}
 static int Main(string[] args){
    string result=Assembly.GetExecutingAssembly().Location+".result";
    if(args.Length>0){ File.AppendAllText(result,String.Join(" ",args)+"\n"); return 0; }
    File.Delete(result);
    DashboardToggle.SetTool(Assembly.GetExecutingAssembly().Location);
    DashboardToggle.Request();
    for(int i=0;i<100&&!File.Exists(result);i++)Thread.Sleep(50);
    Thread.Sleep(100);
    if(File.ReadAllText(result)!="--compositorcmd system_dashboard_toggle\n")return 1;
    Console.WriteLine("PASS standalone simulated compositor command");return 0;
 }
}
