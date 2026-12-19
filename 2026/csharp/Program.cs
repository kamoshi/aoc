using AoC.Solutions;

var text = File.ReadAllText("../.input/03");

var day = new Day03(text);

var resA = day.SolveA();
Console.WriteLine($"A: {resA}");

// var resB = day.SolveB();
// Console.WriteLine($"B: {resB}");
