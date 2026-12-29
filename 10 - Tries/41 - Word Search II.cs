/* 
LEFTOFF
	While this solution technically "works", it is really clunky and slow - barely beats anything on space and time
	complexity.

	Isn't the BFS approach supposed to be more efficient? Look into how that is implemented.

	Also I just generally don't like how this ended up getting structured. After pausing and returning to it a number
	of times, and revising my planning multiple times in the middle of implementing it, the whole ended up being a hot
	mess.
	
	Would like to take a second attempt at it at some point.
 */

public class Solution {
	public List<string> FindWords(char[][] board, string[] words) {
		int rows = board.Length;
		int cols = board[0].Length;
		
		// List of found words.
		HashSet<string> result = new();
		
		// First, build a trie representing all of our available words.
		TrieNode trie = new TrieNode(' ');
		
		foreach (var word in words)
		{
			trie.Insert(word.AsSpan());
		}
		
		// Perform a DFS search starting from each cell.
		for (int r=0; r<rows; r++)
		{
			for (int c=0; c<cols; c++)
			{
				// TODO - Would stack be easier / cleaner / more efficient? Just push + pop as needed?
				HashSet<(int r, int c)> visited = new();
				
				var found = DFS((r, c), "", trie, visited);
				
				if (found != null)
				{
					result.UnionWith(found);
				}
			}
		}
		
		return result.ToList();
	
		// Performs a DFS search from the given cell, and returns any complete words that can be found through this cell.
		//
		//      - "currentWord" represents the word built from earlier calls to DFS (or an empty string, if this is the first call).
		//      - "currentNode" points to the current node we are visiting in the word trie.
		//      - "currentPath" represents all cells that have been visited on the current path.
		List<string> DFS((int r, int c) cell, string currentWord, TrieNode currentNode, HashSet<(int r, int c)> currentPath)
		{
			char currChar = board[cell.r][cell.c];
			
			// If the trie does not have a child matching the current cell, fail out.
			TrieNode child;
			if (!currentNode.TryFind(currChar, out child))
			{
				return null;
			}
			
			// Mark the current cell as being part of the current path.
			currentPath.Add(cell);
			
			// Update current word.
			currentWord += currChar;
			
			// If this node is a complete word, add the current word to our result.
			List<string> result = new();
			
			if (child.IsCompleteWord)
			{
				result.Add(currentWord);
			}
			
			// Recurse on each valid neighbor.
			var validNeighbors = GetValidNeighbors(cell, rows, cols, currentPath);
			foreach (var neighbor in validNeighbors)
			{
				var found = DFS(neighbor, currentWord, child, currentPath);
				
				if (found != null)
				{
					result.AddRange(found);
				}
			}
			
			// Remove current cell from current path.
			currentPath.Remove(cell);
			
			return result;
		}
	}
	
	// Returns all adjacent, orthogonal neighbors to the given cell.
	List<(int r, int c)> GetNeighbors((int r, int c) cell) {
		return new List<(int, int)> {
			(cell.r - 1, cell.c),		// UP
			(cell.r + 1, cell.c),		// DOWN
			(cell.r, cell.c - 1),		// LEFT
			(cell.r, cell.c + 1)		// RIGHT
		};
	}

	// Returns all adjacent, orthogonal neighbors to the given cell, which are not OOB and have not yet been visited.
	List<(int r, int c)> GetValidNeighbors((int r, int c) currentCell, int rows, int cols, HashSet<(int r, int c)> currentPath)
	{
		return GetNeighbors(currentCell)
			.Where(cell => !IsOOB(cell, rows, cols) && !currentPath.Contains(cell))
			.ToList();
	}
	
	// Determines if a cell is outside the bounds of the grid.
	bool IsOOB((int r, int c) cell, int rows, int cols)
	{
		return cell.r < 0 || cell.r >= rows || cell.c < 0 || cell.c >= cols;
	}
}

public class TrieNode
{
	public Dictionary<char, TrieNode> Children = new Dictionary<char, TrieNode>();
	public bool IsCompleteWord = false;
	public char NodeChar;

	public TrieNode(char c) {
		NodeChar = c;
	}

	// Returns true if a child node exists with the given character, false otherwise. If the node exists, it is returned via the "child" out var.
	public bool TryFind(char c, out TrieNode child)
	{
		return Children.TryGetValue(c, out child);
	}
	
	// Insert a word as a sub-trie of the current node. Recursive.
	public void Insert(ReadOnlySpan<char> word)
	{
		// An empty word indicates that we're at the end of the insert, and that this final node should be marked as a complete word.
		if (word.IsEmpty)
		{
			IsCompleteWord = true;
			return;
		}
		
		char firstChar = word[0];
		
		// Get the child matching the first character (or create and add it if needed).
		TrieNode child;
		if (!TryFind(firstChar, out child))
		{
			child = new TrieNode(firstChar);
			Children[firstChar] = child;
		}
		
		// Recurse: call insert on this child node with the remaining substring.
		child.Insert(word[1..]);
	}
}