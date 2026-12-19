var text = File.ReadAllText("../.input/01");
var day01 = new Day01(text);

var resA = day01.SolveA();
var resB = day01.SolveB();

Console.WriteLine($"A: {resA} \nB: {resB}");
