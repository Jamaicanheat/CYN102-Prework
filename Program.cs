using System.IO;

// Challenge 1
File.WriteAllText("intro.txt", "Hello, my name is Wayne Lecky");

// Challenge 2
File.SetAttributes("permanent.txt", FileAttributes.ReadOnly);

// Challenge 3
File.Copy("random.txt", "copy.txt", overwrite: true);
