namespace AdventureGame;

public class Grue
{
    public int Row { get; private set; }
    public int Col { get; private set; }

    public Grue(int row, int col)
    {
        Row = row;
        Col = col;
    }

    public void MoveToward(Room[,] dungeon, int targetRow, int targetCol)
    {
        Queue<(int row, int col)> queue = new();
        Dictionary<(int row, int col), (int row, int col)> parent = new();

        var start = (Row, Col);
        var target = (targetRow, targetCol);

        queue.Enqueue(start);
        parent[start] = start;

        int[] rowMoves = { -1, 1, 0, 0 };
        int[] colMoves = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current == target)
                break;

            for (int i = 0; i < 4; i++)
            {
                int nextRow = current.row + rowMoves[i];
                int nextCol = current.col + colMoves[i];

                if (!IsValidRoom(dungeon, nextRow, nextCol))
                    continue;

                var next = (nextRow, nextCol);

                if (parent.ContainsKey(next))
                    continue;

                parent[next] = current;
                queue.Enqueue(next);
            }
        }

        if (!parent.ContainsKey(target))
            return;

        var step = target;

        while (parent[step] != start)
        {
            step = parent[step];
        }

        Row = step.Item1;
        Col = step.Item2;
    }

    private bool IsValidRoom(Room[,] dungeon, int row, int col)
    {
        return row >= 0 &&
               row < dungeon.GetLength(0) &&
               col >= 0 &&
               col < dungeon.GetLength(1) &&
               dungeon[row, col] != null;
    }
}