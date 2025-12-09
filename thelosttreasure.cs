using System;
using System.IO;

class TextAdventure
{
  // Text Adventure Game--The Lost Treasure: By Makayla Baker--A00304791 
    
    // Global variables
    static string playerName;
    static int playerHealth = 100;
    static bool hasKey = false;
    static bool hasTorch = false;
    static bool treasureFound = false;
    static string[] inventory = new string[3];
    static int itemCount = 0;

    // Tracks how many major scenes the player has reached
    static int sceneProgress = 0;

    static void Main(string[] args)
    {
        bool playAgain = true;

        while (playAgain)
        {
            // Reset game variables
            playerHealth = 100;
            hasKey = false;
            hasTorch = false;
            treasureFound = false;
            itemCount = 0;
            sceneProgress = 0;

            StartGame();
            Scene1_Beach();
            EndGame();

            Console.WriteLine("\nPlay again? (yes/no)");
            string response = Console.ReadLine().ToLower();
            playAgain = (response == "yes" || response == "y");
            Console.Clear();
        }

        Console.WriteLine("Thanks for playing!");
    }

    // Displays player stats
    static void DisplayStatus()
    {
        Console.WriteLine("\n--- Player Status ---");
        Console.WriteLine($"Name: {playerName}");
        Console.WriteLine($"Health: {playerHealth}");
        Console.Write("Inventory: ");
        if (itemCount == 0)
        {
            Console.WriteLine("Empty");
        }
        else
        {
            for (int i = 0; i < itemCount; i++)
            {
                Console.Write(inventory[i] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine("---------------------\n");
    }

    // Welcomes player
    static void StartGame()
    {
        Console.Clear();
        Console.WriteLine("Welcome to 'The Lost Treasure'!");
        Console.Write("Enter your name: ");
        playerName = Console.ReadLine();

        Console.WriteLine($"\nHello, {playerName}! Your adventure begins now.");
        Console.WriteLine("Instructions: Choose your fate by typing a number.\n");
    }

    // Logs current status to a CSV file named as playerName
    static void LogStatus()
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(playerName + ".csv", true))
            {
                writer.Write($"{playerHealth},{hasKey},{hasTorch},{treasureFound},{itemCount}");
                for (int i = 0; i < itemCount; i++)
                {
                    writer.Write($",{inventory[i]}");
                }
                writer.WriteLine();
            }
            Console.WriteLine("Status logged successfully!\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error logging status: " + ex.Message + "\n");
        }
    }

    // BEACH
    static void Scene1_Beach()
    {
        sceneProgress++;

        Console.WriteLine("Your eyes feel heavy, you have a mirgaine and there is sand in your hair. You look up and you are on a tropical beach with absolutely no clue as to how you got there...");
        DisplayStatus();

        Console.WriteLine("What will you do?");
        Console.WriteLine("1. Explore the jungle");
        Console.WriteLine("2. Search the beach");
        Console.WriteLine("3. Log Status");

        int choice = GetChoice(3);

        if (choice == 1)
            Scene2_Jungle();
        else if (choice == 2)
            Scene2_BeachSearch();
        else if (choice == 3)
        {
            LogStatus();
            Scene1_Beach(); // Repeat scene after logging
        }
    }

    // JUNGLE
    static void Scene2_Jungle()
    {
        sceneProgress++;
        Console.Clear();

        Console.WriteLine("You enter the damp jungle. You slip and hit your head on a rock!");
        ModifyHealth(-20);

        Console.WriteLine("You see a glowing torch buried in the dirt. Should it be picked up?");
        Console.WriteLine("1. Yes");
        Console.WriteLine("2. No");
        Console.WriteLine("3. Log Status");

        int choice = GetChoice(3);
        if (choice == 1)
        {
            AddItem("Torch");
            hasTorch = true;
        }
        else if (choice == 3)
        {
            LogStatus();
            // Continue the scene without skipping "No"
        }

        Console.WriteLine("\nTwo paths appear:");
        Console.WriteLine("1. Follow the sound of running water");
        Console.WriteLine("2. Enter a dark cave");
        Console.WriteLine("3. Log Status");

        choice = GetChoice(3);

        if (choice == 1)
            Scene3_River();
        else if (choice == 2)
            Scene3_Cave();
        else if (choice == 3)
        {
            LogStatus();
            Scene2_Jungle(); // Repeat scene after logging
        }
    }

    // BEACH SEARCH
    static void Scene2_BeachSearch()
    {
        sceneProgress++;
        Console.Clear();

        Console.WriteLine("You find a small buried chest. Inside is a key of some sort. Add it to your inventory?");
        Console.WriteLine("1. Yes");
        Console.WriteLine("2. No");
        Console.WriteLine("3. Log Status");

        int choice = GetChoice(3);
        if (choice == 1)
        {
            AddItem("Key");
            hasKey = true;
        }
        else if (choice == 3)
        {
            LogStatus();
        }

        Console.WriteLine("\nFootprints lead to an abandoned village...");
        Scene3_Village();
    }

    // CAVE
    static void Scene3_Cave()
    {
        sceneProgress++;
        Console.Clear();

        Console.WriteLine("You reach a dark cave. It looks dangerous without a torch.");
        Console.WriteLine("1. Proceed");
        Console.WriteLine("2. Log Status");

        int choice = GetChoice(2);
        if (choice == 2)
        {
            LogStatus();
        }

        if (hasTorch)
        {
            Console.WriteLine("You light your torch and proceed deeper.");
        }
        else
        {
            Console.WriteLine("You trip in the darkness and break your ankle!");
            ModifyHealth(-40);
        }

        Scene4_Underworld();
    }

    // VILLAGE
    static void Scene3_Village()
    {
        sceneProgress++;
        Console.Clear();

        Console.WriteLine("You arrive at an abandoned village. A locked chest sits in the center.");
        Console.WriteLine("1. Open chest / Continue");
        Console.WriteLine("2. Log Status");

        int choice = GetChoice(2);
        if (choice == 2)
        {
            LogStatus();
        }

        if (hasKey)
        {
            Console.WriteLine("You unlock the chest and find a treasure map!");
            AddItem("Treasure Map");
        }
        else
        {
            Console.WriteLine("You cannot open the chest.");
        }

        Console.WriteLine("\nA narrow trail leads away from the village...");
        Scene4_Map();
    }

    // RIVER
    static void Scene3_River()
    {
        sceneProgress++;
        Console.Clear();

        Console.WriteLine("You find a river with dangerous currents.");
        Console.WriteLine("1. Swim across (extremely risky)");
        Console.WriteLine("2. Follow the riverbank");
        Console.WriteLine("3. Log Status");

        int choice = GetChoice(3);
        if (choice == 3)
        {
            LogStatus();
        }

        if (choice == 1)
        {
            Console.WriteLine("\nThe current drags you downstream!");
            ModifyHealth(-40);
        }

        Scene4_IslandClearing();
    }

    // UNDERWORLD
    static void Scene4_Underworld()
    {
        sceneProgress++;
        Console.Clear();

        Console.WriteLine("You stumble into an underground chamber with a massive locked stone door.");
        Console.WriteLine("1. Attempt to open / Continue");
        Console.WriteLine("2. Log Status");

        int choice = GetChoice(2);
        if (choice == 2)
        {
            LogStatus();
        }

        if (hasKey && sceneProgress >= 4)
        {
            Console.WriteLine("You use the key and the door opens... revealing the LOST TREASURE... WHAT THIS IS CRAZY YOU ARE RICH NOW WHATTTTT!");
            treasureFound = true;
        }
        else if (!hasKey)
        {
            Console.WriteLine("You cannot open the door. The chamber VIOLENTLY shakes and rocks fall on your head..oh god that is alot of blood!");
            ModifyHealth(-30);
        }
        else
        {
            Console.WriteLine("You sense you're close, but something is missing...");
        }
    }

    // ISLAND CLEARING
    static void Scene4_IslandClearing()
    {
        sceneProgress++;
        Console.Clear();

        Console.WriteLine("You reach a clearing. A large chest sits in the center.");
        Console.WriteLine("1. Attempt to open / Continue");
        Console.WriteLine("2. Log Status");

        int choice = GetChoice(2);
        if (choice == 2)
        {
            LogStatus();
        }

        if (hasKey && sceneProgress >= 4)
        {
            Console.WriteLine("You open the chest and discover the LOST TREASURE! WHATTTT YOU BETTER SHARE!!!!");
            treasureFound = true;
        }
        else
        {
            Console.WriteLine("The chest is locked. You need more clues or the key.");
        }
    }

    // MAP PATH
    static void Scene4_Map()
    {
        sceneProgress++;
        Console.Clear();

        Console.WriteLine("Using the map, you follow hidden markings to a secret cave entrance.");
        Console.WriteLine("1. Proceed / Continue");
        Console.WriteLine("2. Log Status");

        int choice = GetChoice(2);
        if (choice == 2)
        {
            LogStatus();
        }

        if (hasTorch && sceneProgress >= 4)
        {
            Console.WriteLine("You use your torch and navigate safely, finding the LOST TREASURE! YOU ARE A LEGEND!");
            treasureFound = true;
        }
        else if (!hasTorch)
        {
            Console.WriteLine("The cave is too dark. You slip and injure your wrists.");
            ModifyHealth(-30);
        }
        else
        {
            Console.WriteLine("You feel you're missing something important...");
        }
    }

    // END GAME
    static void EndGame()
    {
        Console.WriteLine("\n--- END OF GAME ---");

        if (playerHealth <= 0)
        {
            Console.WriteLine("You died on your journey. Game Over.");
        }
        else if (treasureFound)
        {
            Console.WriteLine("CONGRATULATIONS! You found the lost treasure, YOU ARE THE CHOSEN ONE!");
        }
        else
        {
            Console.WriteLine("You somehow survived, but did not find the treasure this time.");
        }
    }

    // HELPERS 
    static int GetChoice(int max)
    {
        int choice;
        while (true)
        {
            Console.Write("Enter choice: ");
            if (int.TryParse(Console.ReadLine(), out choice) && choice >= 1 && choice <= max)
                return choice;

            Console.WriteLine("Invalid input. Try again.");
        }
    }

    static void ModifyHealth(int amount)
    {
        playerHealth += amount;
        if (playerHealth < 0) playerHealth = 0;

        if (amount < 0)
            Console.WriteLine($"\nYou lost {-amount} health!");
        else
            Console.WriteLine($"\nYou gained {amount} health!");

        DisplayStatus();
    }

    static void AddItem(string item)
    {
        if (itemCount < 3)
        {
            inventory[itemCount] = item;
            itemCount++;
            Console.WriteLine($"{item} added to inventory.\n");
        }
        else
        {
            Console.WriteLine("Inventory full!\n");
        }
    }
}

