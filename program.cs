using FleetManager.Data;
using FleetManager.Services;
using FleetManager.UI;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var repository = new FleetRepository("fleet.json");
var service = new FleetService(repository);

new ConsoleMenu(service).Run();
