//bsd
//using System.CommandLine;

//var bundleCommand = new Command("bundle", "Bundle files together");
//bundleCommand.SetHandler(() =>
//{
//    Console.WriteLine("bundle command");
//});
//var rootCommant = new RootCommand("root command for bundler for CLI");
//rootCommant.AddCommand(bundleCommand);

//rootCommant.InvokeAsync(args);

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

using System.CommandLine;
using System.IO;
using System.IO.Compression;

var bundleCommand = new Command("bundle", "Bundle files together")
{
    new Option<string>(
        "--output",
        "The output file name for the bundled files."
    )
};

// פרמטרים לקבלת רשימה של קבצים
var filesOption = new Option<string[]>(
    "files",
    "The list of files to bundle."
);

bundleCommand.AddOption(filesOption);

bundleCommand.SetHandler((string output, string[] files) =>
{
    // לוודא שהקבצים קיימים
    foreach (var file in files)
    {
        if (!File.Exists(file))
        {
            Console.WriteLine($"Error: The file '{file}' does not exist.");
            return;
        }
    }

    // אריזת הקבצים לקובץ zip
    try
    {
        using (var zip = ZipFile.Open(output, ZipArchiveMode.Create))
        {
            foreach (var file in files)
            {
                zip.CreateEntryFromFile(file, Path.GetFileName(file));
            }
        }

        Console.WriteLine($"Successfully bundled files into {output}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
});

var rootCommand = new RootCommand("Root command for bundler CLI");
rootCommand.AddCommand(bundleCommand);

await rootCommand.InvokeAsync(args);
