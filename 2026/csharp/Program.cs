var text = File.ReadAllText("../.input/02");
var day02 = new Day02(text);

var resA = day02.SolveA();
Console.WriteLine($"A: {resA}");

var resB = day02.SolveB();
Console.WriteLine($"B: {resB}");
