// See https://aka.ms/new-console-template for more information
using C_STORE_SCP_DEMO.Services;
using FellowOakDicom;
using FellowOakDicom.Imaging;
using FellowOakDicom.Network;

new DicomSetupBuilder()
    .RegisterServices(s => s.AddFellowOakDicom().AddTranscoderManager<FellowOakDicom.Imaging.NativeCodec.NativeTranscoderManager>())
    .RegisterServices(s => s.AddFellowOakDicom().AddImageManager<ImageSharpImageManager>())
    .SkipValidation()
    .Build();


Console.WriteLine("Hello, World!");

var port = args != null && args.Length > 0 && int.TryParse(args[0], out int tmp) ? tmp : 11112;
Console.WriteLine($"Starting C-Store SCP server on port {port}");

using (var server = DicomServerFactory.Create<SCPService>(port))
{
    // end process
    Console.WriteLine("Press <return> to end...");
    Console.ReadLine();
}