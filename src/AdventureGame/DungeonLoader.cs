namespace AdventureGame;

public class DungeonLoader
{
    public Room[,] Load(string path, out int startRow, out int startCol, out int exitRow, out int exitCol)
    {
        string[] lines = File.ReadAllLines(path);

        int rows = lines.Length;
        int cols = lines.Max(line => line.Length);

        Room[,] dungeon = new Room[rows, cols];

        startRow = -1;
        startCol = -1;
        exitRow = -1;
        exitCol = -1;

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < lines[row].Length; col++)
            {
                char tile = lines[row][col];

                if (tile == '#')
                    continue;

                Room room = new Room();
                room.SetDescription($"Room ({row}, {col})");

                // Por defecto, las habitaciones normales serán iluminadas
                room.SetLit(true);
                if (tile == 'S')
                {
                    startRow = row;
                    startCol = col;
                    room.SetLit(true);
                    room.SetDescription("Start Room");
                }
                else if (tile == 'E')
                {
                    exitRow = row;
                    exitCol = col;
                    room.SetExit(true);
                    room.SetLit(true);
                    room.SetDescription("Dungeon Exit");
                }
                else if (tile == 'T')
                {
                    room.SetChest(true);
                    room.SetDescription("Treasure Room");
                }
                else if (tile == 'L')
                {
                    room.SetLamp(true);
                    room.SetLit(true);
                    room.SetDescription("Lamp Room");
                }
                else if (tile == 'G')
                {
                    room.SetLit(false);
                    room.SetDescription("Grue Lair");
                }
                else if (tile == 'K')
                {
                    room.SetKey(true);
                    room.SetLit(true);
                    room.SetDescription("Key Room");
                }

                dungeon[row, col] = room;
            }
        }

        ConnectRooms(dungeon);

        if (startRow == -1 || startCol == -1)
            throw new Exception("DungeonTemplate.txt must contain a Start room marked with S.");

        if (exitRow == -1 || exitCol == -1)
            throw new Exception("DungeonTemplate.txt must contain an Exit room marked with E.");

        return dungeon;
    }

    private void ConnectRooms(Room[,] dungeon)
    {
        int rows = dungeon.GetLength(0);
        int cols = dungeon.GetLength(1);

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                Room room = dungeon[row, col];

                if (room == null)
                    continue;

                room.SetNorth(row > 0 && dungeon[row - 1, col] != null);
                room.SetSouth(row < rows - 1 && dungeon[row + 1, col] != null);
                room.SetWest(col > 0 && dungeon[row, col - 1] != null);
                room.SetEast(col < cols - 1 && dungeon[row, col + 1] != null);
            }
        }
    }
}