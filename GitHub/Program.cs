using Microsoft.VisualBasic;
using System.Net.Http.Headers;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;

namespace GitHub
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Repository mainRepository = new Repository("Main");
            List<Repository> repositories = new List<Repository>();
            List<Account> accounts = new List<Account>();
            bool continueProgram = true;

            while (continueProgram)
            {
                PrintInfo();
                bool isUserInputParseSuccess = int.TryParse(Console.ReadLine(), out int userInput);

                if (isUserInputParseSuccess)
                {
                    if (userInput == 1)
                    {
                        Console.WriteLine("Enter name of new repository");
                        string nameOfNewRepository = Console.ReadLine();

                        if (!string.IsNullOrEmpty(nameOfNewRepository))
                        {
                            Repository repository = new Repository(nameOfNewRepository);
                            repositories.Add(repository);
                            Branch masterBranch = new Branch("Master");
                            repositories[0].Branches.Add(masterBranch);
                            Account mainAccount = new Account("Main");
                            Console.WriteLine("Success");
                        }
                        else
                        {
                            Console.WriteLine("Wrong input");
                        }
                    }
                    else if (userInput == 2)
                    {
                        Console.WriteLine("Enter name of new file");
                        string nameOfFile = Console.ReadLine();

                        if (!string.IsNullOrEmpty(nameOfFile))
                        {
                            Console.WriteLine("Enter text of file");
                            string textOfFile = Console.ReadLine();

                            if (!string.IsNullOrEmpty(textOfFile))
                            {
                                Random random = new Random();
                                int id = random.Next(1, 10000);
                                File findedFile = GetFileById(repositories[0].Files, id);

                                if (findedFile == null)
                                {

                                    File file = new File(nameOfFile, textOfFile, id);
                                    repositories[0].Files.Add(file);
                                    Console.WriteLine("Success");
                                }
                                else
                                {
                                    Console.WriteLine("Failed to create id for file. Try again");
                                }
                            }
                        }
                    }
                    else if (userInput == 3)
                    {
                        Account activeAccount = GetActiveAccount(accounts);

                        if (activeAccount != null)
                        {
                            Console.WriteLine("Enter name of new commit");
                            string nameOfNewCommit = Console.ReadLine();

                            if (!string.IsNullOrEmpty(nameOfNewCommit))
                            {
                                bool commitIsNotCompleted = true;
                                List<File> filesForCommit = new List<File>();

                                while (commitIsNotCompleted)
                                {
                                    Console.WriteLine("Enter name of file to add or 0 to complete");
                                    string nameOfFile = Console.ReadLine();

                                    if (nameOfFile == "0")
                                    {
                                        if (filesForCommit.Count == 0)
                                        {
                                            Console.WriteLine("You have to add at least 1 file to the commit (canceling creation)");
                                            commitIsNotCompleted = false;
                                        }
                                        else
                                        {
                                            Console.WriteLine("Enter decription");
                                            string description = Console.ReadLine();

                                            if (!string.IsNullOrEmpty(description))
                                            {
                                                Console.WriteLine("Commit is created");
                                                bool isIdnotUnique = true;
                                                int idOfCommit = 0;
                                                int trys = 0;
                                                bool successId = false;

                                                while (isIdnotUnique)
                                                {
                                                    Random random = new Random();
                                                    int id = random.Next(1, 10000);
                                                    Commit findedCommit = GetCommitById(repositories[0].Branches[0].Log, id);

                                                    if (findedCommit == null)
                                                    {
                                                        idOfCommit = id;
                                                        successId = true;
                                                        isIdnotUnique = false;
                                                    }
                                                    else
                                                    {
                                                        trys++;

                                                        if (trys > 50)
                                                        {
                                                            Console.WriteLine("Too much tryes to create id. Try again");
                                                            isIdnotUnique = false;
                                                        }
                                                    }
                                                }

                                                if (successId)
                                                {
                                                    Commit commit = new Commit(nameOfNewCommit, filesForCommit, activeAccount, description, idOfCommit);
                                                    Console.WriteLine("Enter name of branch");
                                                    string nameOfBranch = Console.ReadLine();
                                                    Branch findedBranch = GetBranchByName(repositories[0].Branches, nameOfBranch);

                                                    if (findedBranch != null)
                                                    {
                                                        findedBranch.Log.Add(commit);
                                                        Console.WriteLine("Commit has been created");
                                                        commitIsNotCompleted = false;
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("Branch with that name is not exists");
                                                    }

                                                }
                                            }
                                        }
                                    }
                                    else if (!string.IsNullOrEmpty(nameOfFile))
                                    {
                                        File findedFile = GetFileByname(nameOfFile, repositories[0].Files);

                                        if (findedFile != null)
                                        {
                                            filesForCommit.Add(findedFile);
                                            Console.WriteLine("File has been saved");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Wrong name of file");
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("No active account");
                        }
                    }
                    else if (userInput == 4)
                    {
                        Console.WriteLine("Enter name of new account");
                        string nameOfNewAccount = Console.ReadLine();

                        if (!string.IsNullOrEmpty(nameOfNewAccount))
                        {
                            Account account = new Account(nameOfNewAccount);
                            accounts.Add(account);
                            Console.WriteLine("Success");
                        }
                        else
                        {
                            Console.WriteLine("Empty input");
                        }
                    }
                    else if (userInput == 5)
                    {
                        GetAccounts(accounts);
                    }
                    else if (userInput == 6)
                    {
                        Console.WriteLine("Enter name of account");
                        string nameOfAccount = Console.ReadLine();

                        if (!string.IsNullOrEmpty(nameOfAccount))
                        {
                            Account findedAccount = GetAccountByName(accounts, nameOfAccount);

                            if (findedAccount != null)
                            {
                                Account activeAccount = GetActiveAccount(accounts);

                                if (activeAccount != null)
                                {
                                    activeAccount.IsActive = false;
                                }

                                findedAccount.IsActive = true;
                                Console.WriteLine("Success");
                            }
                        }
                    }
                    else if (userInput == 7)
                    {
                        Console.WriteLine("Enter name of file");
                        string nameOfFile = Console.ReadLine();

                        if (!string.IsNullOrEmpty(nameOfFile))
                        {
                            File findedFile = GetFileByname(nameOfFile, repositories[0].Files);

                            if (findedFile != null)
                            {
                                Console.WriteLine("Enter 1 to change text and 2 to change name");
                                bool isUserChoicePArseSuccess = int.TryParse(Console.ReadLine(), out int userChoice);

                                if (isUserChoicePArseSuccess)
                                {
                                    if (userChoice == 1)
                                    {
                                        Console.WriteLine("Enter new text of file");
                                        string newTextOfFile = Console.ReadLine();

                                        if (!string.IsNullOrEmpty(newTextOfFile))
                                        {
                                            findedFile.Text = newTextOfFile;
                                            Console.WriteLine("Success");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Empty input");
                                        }
                                    }
                                    else if (userChoice == 2)
                                    {
                                        Console.WriteLine("Enter new name of file");
                                        string newNameOfFile = Console.ReadLine();

                                        if (!string.IsNullOrEmpty(newNameOfFile))
                                        {
                                            findedFile.Name = newNameOfFile;
                                            Console.WriteLine("Success");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Empty input");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Wrong input");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Input is not a number");
                                }

                            }
                            else
                            {
                                Console.WriteLine("Wrong name of file");
                            }
                        }
                    }
                    else if (userInput == 8)
                    {
                        Console.WriteLine("Enter name of file");
                        string nameOfFile = Console.ReadLine();

                        if (!string.IsNullOrEmpty(nameOfFile))
                        {
                            File findedFile = GetFileByname(nameOfFile, repositories[0].Files);

                            if (findedFile != null)
                            {
                                repositories[0].Files.Remove(findedFile);
                                Console.WriteLine("Success");
                            }
                            else
                            {
                                Console.WriteLine("Wrong name of file");
                            }
                        }
                    }
                    else if (userInput == 9)
                    {
                        foreach (Commit commit in repositories[0].Branches[0].Log)
                        {
                            Console.WriteLine($"Id: {commit.Id}, Name: {commit.Name}, Description: {commit.Description}, Account: {commit.Account.Name}");
                        }
                    }
                    else if (userInput == 10)
                    {
                        Console.WriteLine("Enter name of new branch");
                        string nameOfNewBranch = Console.ReadLine();

                        if (!string.IsNullOrEmpty(nameOfNewBranch))
                        {
                            Branch findedBranch = GetBranchByName(repositories[0].Branches, nameOfNewBranch);

                            if (findedBranch == null)
                            {
                                Console.WriteLine("Enter name of branch to copy (you can use \"Master\")");
                                string nameOfBranchToCopy = Console.ReadLine();
                                Branch branchToCopy = GetBranchByName(repositories[0].Branches, nameOfBranchToCopy);

                                if (branchToCopy != null)
                                {
                                    Branch newBranch = new Branch(nameOfNewBranch);

                                    for (int i = 0; i < branchToCopy.Log.Count; i++)
                                    {
                                        newBranch.Log.Add(branchToCopy.Log[i]);
                                    }

                                    repositories[0].Branches.Add(newBranch);
                                    Console.WriteLine("Success");
                                }
                                else
                                {
                                    Console.WriteLine("Branch with that name is not exists");
                                }

                            }
                            else
                            {
                                Console.WriteLine("Branch with that name is already exists");
                            }
                        }
                    }
                    else if (userInput == 11)
                    {
                        Console.WriteLine("Enter name of branch");
                        string nameOfNewBranch = Console.ReadLine();
                        Branch findedBranch = GetBranchByName(repositories[0].Branches, nameOfNewBranch);

                        if (findedBranch != null)
                        {
                            int index = repositories[0].Branches.IndexOf(findedBranch);
                            repositories[0].Branches[index] = repositories[0].Branches[0];
                            repositories[0].Branches[0] = findedBranch;
                            Console.WriteLine("Success");
                        }
                        else
                        {
                            Console.WriteLine("Branch with that name is not exists");
                        }
                    }
                    else if (userInput == 12)
                    {
                        GetBranches(repositories[0].Branches);
                    }
                    else if (userInput == 13)
                    {
                        Console.WriteLine("Enter name of branch to reset");
                        string nameOfBranchToReset = Console.ReadLine();
                        Branch findedBranch = GetBranchByName(repositories[0].Branches, nameOfBranchToReset);

                        if (findedBranch != null)
                        {
                            Console.WriteLine("Enter id of commit to reset");
                            bool isIdParseSuccess = int.TryParse(Console.ReadLine(), out int idOfCommitToReset);

                            if (isIdParseSuccess == true)
                            {
                                Commit commit = GetCommitById(findedBranch.Log, idOfCommitToReset);

                                if (commit != null)
                                {
                                    for (int i = findedBranch.Log.Count - 1; i >= 0; i--)
                                    {
                                        if (findedBranch.Log[i].Id == idOfCommitToReset)
                                        {
                                            break;
                                        }
                                        else
                                        {
                                            findedBranch.Log.RemoveAt(i);
                                        }
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("This commit is not exists");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Input is not a number");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Branch with that name is not exists");
                        }
                    }
                    else if (userInput == 14)
                    {
                        Console.WriteLine("Enter name of first commit");
                        string nameOffirstCommit = Console.ReadLine();

                        Console.WriteLine("Enter name of second commit");
                        string nameOfSecondCommit = Console.ReadLine();

                        if (!string.IsNullOrEmpty(nameOffirstCommit) && !string.IsNullOrEmpty(nameOfSecondCommit))
                        {
                            Commit firstFindedCommit = GetCommitByName(repositories[0].Branches[0].Log, nameOffirstCommit);
                            Commit secondFindedCommit = GetCommitByName(repositories[0].Branches[0].Log, nameOfSecondCommit);

                            int firstCommitIndex = repositories[0].Branches[0].Log.IndexOf(firstFindedCommit);
                            int secondCommitIndex = repositories[0].Branches[0].Log.IndexOf(secondFindedCommit);

                            if (firstCommitIndex < secondCommitIndex)
                            {
                                for (int i = 0; i < firstFindedCommit.Files.Count; i++)
                                {
                                    for (int j = 0; j < secondFindedCommit.Files.Count; j++)
                                    {
                                        if (firstFindedCommit.Files[i].Id == secondFindedCommit.Files[j].Id)
                                        {
                                            if (firstFindedCommit.Files[i].Text != secondFindedCommit.Files[j].Text)
                                            {
                                                Console.WriteLine($"File: {firstFindedCommit.Files[i].Name}, Text in first commit: {firstFindedCommit.Files[i].Text}, Text in second commit: {secondFindedCommit.Files[j].Text}");
                                            }
                                        }

                                        if (firstFindedCommit.Files[i].Id == secondFindedCommit.Files[j].Id)
                                        {
                                            if (firstFindedCommit.Files[i].Name != secondFindedCommit.Files[j].Name)
                                            {
                                                Console.WriteLine($"Name of  first commit: {firstFindedCommit.Files[i].Name}, Name of second commit: {secondFindedCommit.Files[j].Name}");
                                            }
                                        }
                                    }
                                }

                                for (int i = 0; i < secondFindedCommit.Files.Count; i++)
                                {
                                    int id = secondFindedCommit.Files[i].Id;
                                    File findedFile = GetFileById(firstFindedCommit.Files, secondFindedCommit.Files[i].Id);

                                    if (findedFile == null)
                                    {
                                        Console.WriteLine($"File: {secondFindedCommit.Files[i].Name} is not in first commit");
                                    }
                                }

                                for (int i = 0; i < firstFindedCommit.Files.Count; i++)
                                {
                                    int id = firstFindedCommit.Files[i].Id;
                                    File findedFile = GetFileById(secondFindedCommit.Files, firstFindedCommit.Files[i].Id);

                                    if (findedFile == null)
                                    {
                                        Console.WriteLine($"File: {firstFindedCommit.Files[i].Name} is not in second commit");
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Commits cant be same and first commit has to be older than second");
                            }
                        }
                    }
                    else if (userInput == 0)
                    {
                        Console.WriteLine("Goodbye");
                        continueProgram = false;
                    }
                    else
                    {
                        Console.WriteLine("Wrong input");
                    }
                }
                else
                {
                    Console.WriteLine("Input is not a number");
                }
            }
        }

        static void PrintInfo()
        {
            Console.WriteLine("Enter 1 to make a new repository");
            Console.WriteLine("Enter 2 to add new file");
            Console.WriteLine("Enter 3 to make a new commit");
            Console.WriteLine("Enter 4 to make a new account");
            Console.WriteLine("Enter 5 to see all accounts");
            Console.WriteLine("Enter 6 to change current account");
            Console.WriteLine("Enter 7 to change name or text in file");
            Console.WriteLine("Enter 8 to delete a file");
            Console.WriteLine("Enter 9 to see all commits");
            Console.WriteLine("Enter 10 to make a new branch");
            Console.WriteLine("Enter 11 to change current branch");
            Console.WriteLine("Enter 12 to see all branches");
            Console.WriteLine("Enter 13 to reset branch");
            Console.WriteLine("Enter 14 to see difference between 2 commits");
            Console.WriteLine("Enter 0 to stop the program");
        }

        static File GetFileByname(string nameOfFile, List<File> files)
        {
            foreach (File file in files)
            {
                if (file.Name == nameOfFile)
                {
                    return file;
                }
            }

            return null;
        }

        static void GetAccounts(List<Account> accounts)
        {
            int accountNumber = 1;
            Account currentAccount = null;

            foreach (Account account in accounts)
            {
                if (account.IsActive != true)
                {
                    Console.WriteLine($"{accountNumber}) {account.Name}");
                    accountNumber++;
                }
                else
                {
                    currentAccount = account;
                }
            }

            if (currentAccount != null)
            {
                Console.WriteLine($"Current account: {currentAccount.Name}");
            }
            else
            {
                Console.WriteLine("None of accounts are in use now");
            }
        }

        static Account GetAccountByName(List<Account> accounts, string nameOfAccount)
        {
            foreach (Account account in accounts)
            {
                if (account.Name == nameOfAccount)
                {
                    return account;
                }
            }

            return null;
        }

        static Account GetActiveAccount(List<Account> accounts)
        {
            foreach (Account account in accounts)
            {
                if (account.IsActive == true)
                {
                    return account;
                }
            }

            return null;
        }

        static Commit GetCommitById(List<Commit> commits, int id)
        {
            foreach (Commit commit in commits)
            {
                if (commit.Id == id)
                {
                    return commit;
                }
            }
            return null;
        }

        static Branch GetBranchByName(List<Branch> branches, string nameOfBranch)
        {
            foreach (Branch branch in branches)
            {
                if (branch.Name == nameOfBranch)
                {
                    return branch;
                }
            }
            return null;
        }

        static void GetBranches(List<Branch> branches)
        {
            foreach (Branch branch in branches)
            {
                Console.WriteLine($"Name: {branch.Name}, Commits: {branch.Log.Count}x");
            }
        }

        static Commit GetCommitByName(List<Commit> commits, string nameOfBranch)
        {
            foreach (Commit commit in commits)
            {
                if (commit.Name == nameOfBranch)
                {
                    return commit;
                }
            }
            return null;
        }

        static File GetFileById(List<File> files, int id)
        {
            foreach (File file in files)
            {
                if (file.Id == id)
                {
                    return file;
                }
            }
            return null;
        }
    }
}
