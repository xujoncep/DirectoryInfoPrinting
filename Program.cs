using System;
using System.IO;
using System.Linq;
using System.Text;

namespace DirectoryInfoPrinting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Directory Info Printing Program");

            Program program = new Program();

            string directoryPath = "H:\\Coursera\\IBM-Frontend";

            // Call GetAllDirFilesRecurse
            //program.GetAllDirFilesRecurse(directoryPath);
            //program.GetAllDirFilesIterative(directoryPath);
            program.GetAllDirFilesIterativeStack(directoryPath);
        }

        public void GetAllDirFilesRecurse(string dir, int level = 0)
        {
            try
            {
                DirectoryInfo mainDir = new DirectoryInfo(dir);
                FileSystemInfo[] items = mainDir.GetFileSystemInfos();

                string indentation = new string('-', level + 1);
                Console.WriteLine(indentation + "(D) " + mainDir.Name);

                // First, collect all subdirectories at this level.
                var subdirectories = items.OfType<DirectoryInfo>().ToList();

                // Then, print all files at this level.
                var files = items.OfType<FileInfo>().ToList();
                foreach (var file in files)
                {
                    Console.WriteLine(indentation + "-(F) " + file.Name);
                }

                // Now, recursively process the subdirectories.
                foreach (var subDir in subdirectories)
                {
                    GetAllDirFilesRecurse(subDir.FullName, level + 1);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void GetAllDirFilesRecursiveWithLinq(string dir, int level = 0)
        {
            try
            {
                DirectoryInfo mainDir = new DirectoryInfo(dir);

                // Print the current directory
                string indentation = new string('-', level + 1);
                Console.WriteLine(indentation + "(D) " + mainDir.Name);

                // Print files
                var files = mainDir.GetFileSystemInfos().Where(item => item is FileInfo);
                foreach (FileInfo file in files)
                {
                    Console.WriteLine(indentation + "-(F) " + file.Name);
                }

                // Recursively process subdirectories
                var subDirs = mainDir.GetFileSystemInfos().Where(item => item is DirectoryInfo);
                foreach (DirectoryInfo subDir in subDirs)
                {
                    GetAllDirFilesRecursiveWithLinq(subDir.FullName, level + 1);
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Access denied to: " + dir);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }


        public void GetAllDirFilesWithStack(string rootDir)
        {
            // Initialize the stack with the root directory and its level.
            Stack<(DirectoryInfo directory, int level)> stack = new Stack<(DirectoryInfo, int)>();
            stack.Push((new DirectoryInfo(rootDir), 0));

            while (stack.Count > 0)
            {
                var (currentDir, level) = stack.Pop();

                try
                {
                    // Print the current directory.
                    string indentation = new string('-', level + 1);
                    Console.WriteLine(indentation + "(D) " + currentDir.Name);

                    // Print all files in the current directory.
                    foreach (var file in currentDir.GetFiles())
                    {
                        Console.WriteLine(indentation + "-(F) " + file.Name);
                    }

                    // Push subdirectories onto the stack in reverse order to maintain order.
                    var subDirectories = currentDir.GetDirectories();
                    for (int i = subDirectories.Length - 1; i >= 0; i--)
                    {
                        stack.Push((subDirectories[i], level + 1));
                    }
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine("Access denied to: " + currentDir.FullName);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        public void GetAllDirFilesIterative(string dir)
        {
            try
            {
                // Stack to hold directories to process
                Stack<string> directoriesToProcess = new Stack<string>();
                directoriesToProcess.Push(dir);

                // While there are directories to process
                while (directoriesToProcess.Count > 0)
                {
                    string currentDir = directoriesToProcess.Pop();
                    DirectoryInfo mainDir = new DirectoryInfo(currentDir);
                    FileSystemInfo[] items = mainDir.GetFileSystemInfos();

                    // Indentation based on the directory level
                    int level = currentDir.Split(Path.DirectorySeparatorChar).Length - 1;
                    string indentation = new string('-', level);

                    // Print the current directory
                    Console.WriteLine(indentation + "(D) " + mainDir.Name);

                    // Collect subdirectories and files
                    var subdirectories = items.OfType<DirectoryInfo>().ToList();
                    var files = items.OfType<FileInfo>().ToList();

                    // Print all files at the current level
                    foreach (var file in files)
                    {
                        Console.WriteLine(indentation + "-(F) " + file.Name);
                    }

                    // Push subdirectories onto the stack to process them later
                    foreach (var subDir in subdirectories)
                    {
                        directoriesToProcess.Push(subDir.FullName);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void GetAllDirFilesIterativeStack(string dir)
        {
            try
            {
                // Stack to hold directories to process
                Stack<string> directoriesToProcess = new Stack<string>();
                directoriesToProcess.Push(dir);

                // While there are directories to process
                while (directoriesToProcess.Count > 0)
                {
                    string currentDir = directoriesToProcess.Pop();
                    DirectoryInfo mainDir = new DirectoryInfo(currentDir);
                    FileSystemInfo[] items = mainDir.GetFileSystemInfos();

                    // Indentation based on the directory level
                    int level = currentDir.Split(Path.DirectorySeparatorChar).Length - 1;
                    string indentation = new string('-', level);

                    // Print the current directory
                    Console.WriteLine(indentation + "(D) " + mainDir.Name);

                    // Collect subdirectories and files
                    var subdirectories = items.OfType<DirectoryInfo>().ToList();
                    var files = items.OfType<FileInfo>().ToList();

                    // Print all files at the current level
                    foreach (var file in files)
                    {
                        Console.WriteLine(indentation + "-(F) " + file.Name);
                    }

                    // Push subdirectories onto the stack to process them later
                    foreach (var subDir in subdirectories)
                    {
                        directoriesToProcess.Push(subDir.FullName);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
        public void GetAllDirFilesParallel(string dir)
        {
            try
            {
                // Get all directories and files asynchronously
                var directories = Directory.GetDirectories(dir, "*", SearchOption.AllDirectories);
                var files = Directory.GetFiles(dir, "*", SearchOption.AllDirectories);

                // Use Parallel.ForEach to process directories and files concurrently
                Parallel.ForEach(directories, currentDir =>
                {
                    DirectoryInfo mainDir = new DirectoryInfo(currentDir);
                    int level = currentDir.Split(Path.DirectorySeparatorChar).Length - 1;
                    string indentation = new string('-', level);
                    Console.WriteLine(indentation + "(D) " + mainDir.Name);
                });

                Parallel.ForEach(files, currentFile =>
                {
                    FileInfo file = new FileInfo(currentFile);
                    string indentation = new string('-', file.DirectoryName.Split(Path.DirectorySeparatorChar).Length - 1);
                    Console.WriteLine(indentation + "-(F) " + file.Name);
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
        public void GetAllDirFilesIterativeBFS(string dir)
        {
            try
            {
                // Queue to hold directories to process
                Queue<string> directoriesToProcess = new Queue<string>();
                directoriesToProcess.Enqueue(dir);

                // While there are directories to process
                while (directoriesToProcess.Count > 0)
                {
                    string currentDir = directoriesToProcess.Dequeue();
                    DirectoryInfo mainDir = new DirectoryInfo(currentDir);
                    FileSystemInfo[] items = mainDir.GetFileSystemInfos();

                    // Indentation based on the directory level
                    int level = currentDir.Split(Path.DirectorySeparatorChar).Length - 1;
                    string indentation = new string('-', level);

                    // Print the current directory
                    Console.WriteLine(indentation + "(D) " + mainDir.Name);

                    // Collect subdirectories and files again
                    var subdirectories = items.OfType<DirectoryInfo>().ToList();
                    var files = items.OfType<FileInfo>().ToList();

                    // Print all files at the current level
                    foreach (var file in files)
                    {
                        Console.WriteLine(indentation + "-(F) " + file.Name);
                    }

                    // Enqueue subdirectories to process later (BFS)
                    foreach (var subDir in subdirectories)
                    {
                        directoriesToProcess.Enqueue(subDir.FullName);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }



    }
}

