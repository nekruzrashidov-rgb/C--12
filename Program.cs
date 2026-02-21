

    var numbers = new List<int>() { 1, 2, 3, 2, 5, 2 };

    var numbersA = new List<int>() { 1, 2, 3, 4, 5 };
    var numbersB = new List<int>() { 2, 3, 5 };

    var letters = new List<string>() { "A", "B", "C", "D" };

    var values = new List<int>() { 10, 20, 30, 40, 50 };

    var mixedNumbers = new List<int>() { 5, 1, 4, 2, 3 };

    var clearList = new List<int>() { 1, 2, 3 };

    var minMaxList = new List<int>() { 12, 3, 45, 7, 19 };

    var conditionList = new List<int>() { 1, 2, 3, 4, 5, 6 };

    var shuffleList = new List<int>() { 1, 2, 3, 4, 5 };



    // Task1
    // var end = numbers[numbers.Count - 1];
    // System.Console.WriteLine(end);




    //Task2
    // bool result = numbersB.All(x => numbersA.Contains(x));
    // System.Console.WriteLine(result);




    //Task3
    // letters.Reverse();
    // System.Console.WriteLine(letters);





    //Task4
    // var clearlist = new List<int>(){1, 5, 6, 7};
    // System.Console.WriteLine("aval: " + (clearlist.Count == 0));

    // clearlist.Clear();

    // System.Console.WriteLine("bad: "  + (clearlist.Count == 0));




    //Task5
    // var val = values.GetRange(1, 3);
    // Console.WriteLine(string.Join(", ", val));  




    //Task6
    // mixedNumbers.Sort();
    // Console.WriteLine(string.Join(", ", mixedNumbers));




    //Task7
    // var clearlist = new List<int>(){1, 5, 6, 7};
    // System.Console.WriteLine("aval: " + clearlist.Count());

    // clearlist.Clear();

    // System.Console.WriteLine("bad: " + clearlist.Count());




    //Task8
    // var kalon = minMaxList.Max();
    // var xurd = minMaxList.Min();
    // System.Console.WriteLine("Минимум: " + xurd);
    // System.Console.WriteLine("Максимум: " + kalon);



    
    // Task9
    // foreach (var item in conditionList)
    // {
    //     if(item % 2 == 0)
    // {
    // conditionList.Remove();
    // }
    //     System.Console.Write(item + "   ");
    // }
    conditionList.RemoveAll(x => x % 2 == 0);
    System.Console.WriteLine(string.Join("  " , conditionList));