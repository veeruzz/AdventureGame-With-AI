namespace AdventureGame;

public class AdventureGame
{
    public readonly string GO_NORTH = "W";
    public readonly string GO_SOUTH = "S";
    public readonly string GO_EAST = "D";
    public readonly string GO_WEST = "A";
    public readonly string GET_LAMP = "L";
    public readonly string GET_KEY = "K";
    public readonly string OPEN_CHEST = "O";
    public readonly string QUIT = "Q";

    private Adventurer adventurer;
    private Room[,] dungeon;
    private Grue grue;

    private int aRow;
    private int aCol;

    private int exitRow;
    private int exitCol;

    private bool isChestOpen;
    private bool hasPlayerQuit;
    private bool isAdventureAlive;
    private bool hasPlayerWon;
    private bool isGrueAwake;

    private string lastDirection;

    public void Start()
    {
        Init();
        ShowGameStartScreen();

        string input;

        do
        {
            ShowScene();

            do
            {
                ShowInputOptions();
                input = GetInput();
            }
            while (!IsValidInput(input));

            ProcessInput(input);
            UpdateGameState();
        }
        while (!IsGameOver());

        ShowGameOverScreen();
    }

    private void Init()
    {
        adventurer = new Adventurer();

        DungeonLoader loader = new DungeonLoader();

        string path = Path.Combine(AppContext.BaseDirectory, "res", "DungeonTemplate.txt");

        if (!File.Exists(path))
        {
            path = Path.Combine("res", "DungeonTemplate.txt");
        }

        dungeon = loader.Load(path, out aRow, out aCol, out exitRow, out exitCol);

        isChestOpen = false;
        hasPlayerQuit = false;
        isAdventureAlive = true;
        hasPlayerWon = false;
        isGrueAwake = false;

        lastDirection = string.Empty;

        // El Grue empieza lejos del jugador. En este mapa, queda cerca del Treasure Room.
        grue = new Grue(3, 4);
    }

    private void ShowGameStartScreen()
    {
        Console.WriteLine("Welcome to Adventure Game!");
        Console.WriteLine("Find the key, open the treasure chest, then escape through the dungeon exit.");
        Console.WriteLine("After opening the chest, the Grue will chase you.");
        Console.WriteLine();
    }

    private void ShowScene()
    {
        Room r = dungeon[aRow, aCol];

        if (adventurer.HasLamp() || r.IsLit())
        {
            Console.WriteLine(r.GetDescription());

            if (r.HasLamp())
                Console.WriteLine("There is a lamp here.");

            if (r.HasKey())
                Console.WriteLine("There is a key here.");

            if (r.HasChest())
                Console.WriteLine("There is a treasure chest here.");

            if (r.IsExit())
                Console.WriteLine("You can see the dungeon exit here.");
        }
        else
        {
            Console.WriteLine("This room is pitch black!");
        }

        if (isGrueAwake)
        {
            Console.WriteLine("You hear the Grue moving somewhere in the dungeon...");
        }

        Console.WriteLine();
    }

    private void ShowInputOptions()
    {
        string options = ""
            + $"GO NORTH [{GO_NORTH}] | GO EAST [{GO_EAST}] | GET LAMP [{GET_LAMP}] | OPEN CHEST [{OPEN_CHEST}]\n"
            + $"GO SOUTH [{GO_SOUTH}] | GO WEST [{GO_WEST}] | GET KEY [{GET_KEY}] | QUIT [{QUIT}]\n"
            + "> ";

        Console.Write(options);
    }

    private string GetInput()
    {
        return Console.ReadLine()!.ToUpper();
    }

    private bool IsValidInput(string input)
    {
        string[] validInputs =
        {
            GO_NORTH,
            GO_SOUTH,
            GO_EAST,
            GO_WEST,
            GET_LAMP,
            GET_KEY,
            OPEN_CHEST,
            QUIT
        };

        if (!validInputs.Contains(input))
        {
            Console.WriteLine("ERROR: Invalid input. Please try again.");
            return false;
        }

        return true;
    }

    private void ProcessInput(string input)
    {
        Room r = dungeon[aRow, aCol];

        // Se mantiene la mecánica original:
        // si entras a un cuarto oscuro sin lámpara y no regresas por donde viniste, el Grue te come.
        if (!adventurer.HasLamp() && !r.IsLit() && input != lastDirection)
        {
            Console.WriteLine("You got eaten alive by the Grue in the dark!");
            isAdventureAlive = false;
            return;
        }

        if (input == GO_NORTH)
        {
            GoNorth(r);
        }
        else if (input == GO_SOUTH)
        {
            GoSouth(r);
        }
        else if (input == GO_EAST)
        {
            GoEast(r);
        }
        else if (input == GO_WEST)
        {
            GoWest(r);
        }
        else if (input == GET_LAMP)
        {
            GetLamp(r);
        }
        else if (input == GET_KEY)
        {
            GetKey(r);
        }
        else if (input == OPEN_CHEST)
        {
            OpenChest(r);
        }
        else
        {
            Quit();
        }
    }

    private void UpdateGameState()
    {
        if (!isAdventureAlive || hasPlayerQuit)
            return;

        CheckGrueCollision();

        if (!isAdventureAlive)
            return;

     if (isGrueAwake)
    {
        CheckGrueCollision();

          if (!isAdventureAlive)
            return;

        grue.MoveToward(dungeon, aRow, aCol);
        CheckGrueCollision();
    }   

        if (!isAdventureAlive)
            return;

        Room currentRoom = dungeon[aRow, aCol];

        if (currentRoom.IsExit() && isChestOpen)
        {
            hasPlayerWon = true;
        }
    }

    private void CheckGrueCollision()
    {
        if (grue.Row == aRow && grue.Col == aCol)
        {
            Console.WriteLine("The Grue caught you!");
            isAdventureAlive = false;
        }
    }

    private bool IsGameOver()
    {
        return hasPlayerWon || hasPlayerQuit || !isAdventureAlive;
    }

    private void ShowGameOverScreen()
    {
        if (hasPlayerWon)
        {
            Console.WriteLine("You escaped the dungeon with the treasure. You win!");
        }
        else if (hasPlayerQuit)
        {
            Console.WriteLine("You quit the game.");
        }
        else
        {
            Console.WriteLine("Game Over!");
        }
    }

    private void GoNorth(Room r)
    {
        if (r.HasNorth())
        {
            aRow -= 1;
            lastDirection = GO_SOUTH;
        }
        else
        {
            Console.WriteLine("You cannot go north!\a");
        }
    }

    private void GoSouth(Room r)
    {
        if (r.HasSouth())
        {
            aRow += 1;
            lastDirection = GO_NORTH;
        }
        else
        {
            Console.WriteLine("You cannot go south!\a");
        }
    }

    private void GoEast(Room r)
    {
        if (r.HasEast())
        {
            aCol += 1;
            lastDirection = GO_WEST;
        }
        else
        {
            Console.WriteLine("You cannot go east!\a");
        }
    }

    private void GoWest(Room r)
    {
        if (r.HasWest())
        {
            aCol -= 1;
            lastDirection = GO_EAST;
        }
        else
        {
            Console.WriteLine("You cannot go west!\a");
        }
    }

    private void GetLamp(Room r)
    {
        if (r.HasLamp())
        {
            Console.WriteLine("You got the lamp!");
            adventurer.SetLamp(true);
            r.SetLamp(false);
        }
        else
        {
            Console.WriteLine("There is no lamp in this room.");
        }
    }

    private void GetKey(Room r)
    {
        if (r.HasKey())
        {
            Console.WriteLine("You got the key!");
            adventurer.SetKey(true);
            r.SetKey(false);
        }
        else
        {
            Console.WriteLine("There is no key in this room.");
        }
    }

    private void OpenChest(Room r)
    {
        if (r.HasChest())
        {
            if (adventurer.HasKey())
            {
                Console.WriteLine("You opened the treasure chest!");
                Console.WriteLine("The treasure is yours, but now the Grue is awake. Find the exit!");

                isChestOpen = true;
                isGrueAwake = true;

                r.SetChest(false);
            }
            else
            {
                Console.WriteLine("You do not have the key!");
            }
        }
        else
        {
            Console.WriteLine("There is no chest in this room.");
        }
    }

    private void Quit()
    {
        Console.WriteLine("You quit the game!");
        hasPlayerQuit = true;
    }
}