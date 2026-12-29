public class Solution {
	public string foreignDictionary(string[] words) {
		// Edge case - only 1 word. Not enough information to determine ordering. Return a string containing all distinct chars.
		if (words.Length == 1) {
			return new string(words[0].Distinct().ToArray());
		}

		// Adjacency list mapping a letter to those lexicographically after it.
		var adjList = new Dictionary<char, List<char>>();

		// Compare words 2 at a time.
		int wordPtr = 0;

		while (wordPtr < words.Length - 1) {
			string i = words[wordPtr];
			string j = words[wordPtr + 1];

			// EDGE CASE CHECK: If the 2nd word is a prefix of the 1st word (and not just a duplicate), then this is not a valid
			//      lexicographical ordering (see example 3).
			if (i.StartsWith(j) && i.Length > j.Length) {
				return "";
			}

			// Pointer to the current character being compared.
			int c = 0;

			// Loop while c is in-bounds for at least one of the words.
			while (c < i.Length && c < j.Length) {
				
				// Same character.
				if (i[c] == j[c]) {
					// Add the character to the adj list, if it doesn't already exist.
					adjList.TryAdd(i[c], new List<char>());

					// Increment character index and continue.
					c++;
					continue;
				}

				// Differing characters.
				// Update the 1st character's adj list (initialize it, if necessary) with the 2nd character.
				if (!adjList.TryAdd(i[c], new List<char> {j[c]})) {
					adjList[i[c]].Add(j[c]);
				}

				// Add the 2nd character to the adj list, if it doesn't already exist.
				adjList.TryAdd(j[c], new List<char>());

				// Increment the char pointer before proceeding.
				c++;
				break;
			}

			// Iterate through all remaining chars in the words and add them to the adj list, if missing.
			while (c < i.Length || c < j.Length) {
				if (c < i.Length) {
					adjList.TryAdd(i[c], new List<char>());
				}

				if (c < j.Length) {
					adjList.TryAdd(j[c], new List<char>());
				}

				c++;
			}

			// Increment word pointer and continue.
			wordPtr++;
		}

		// Check for cycles, and fail out if any are detected.
		string lexicoOrder;
		if (HasCycle(adjList, out lexicoOrder))
			return "";

		// Otherwise, return the string representing one valid lexicographical ordering.
		return lexicoOrder;
	}

	// Returns true if a cycle is detected in the adjacency list, otherwise false.
	// If there are no cycles, then the lexicographical order of the characters is returned in the out param "lexicoOrder".
	private bool HasCycle(Dictionary<char, List<char>> adjList, out string lexicoOrder)
	{
		// Visited contains characters already checked.
		var visited = new HashSet<char>();

		// Current path contains characters on the path we are currently exploring.
		var currentPath = new HashSet<char>();

		// Default value for out parameter.
		lexicoOrder = null;

		// String builders for the current post-order path (during DFS), as well as for the lexico order.
		var currentPostOrderPathSB = new StringBuilder();
		var lexicoOrderSB = new StringBuilder();

		// Performs DFS search and returns true if a cycle is detected.
		bool HasCycleDfs(char c)
		{
			// Looped back onto our current path - cycle exists.
			if (currentPath.Contains(c))
				return true;

			// Already confirmed this character is not part of a cycle.
			if (visited.Contains(c))
				return false;

			// Add the char to the current path.
			currentPath.Add(c);

			// Recurse on all neighbors.
			foreach (char neighbor in adjList[c])
			{
				if (HasCycleDfs(neighbor))
					return true;
			}

			// Remove the char from the current path, and mark it as visited.
			currentPath.Remove(c);
			visited.Add(c);

			// Add the current character to the post-order path string.
			currentPostOrderPathSB.Append(c);

			// No cycles found.
			return false;
		}

		// Check each key in the adjacency list for cycles.
		foreach (char c in adjList.Keys)
		{
			// Skip completed nodes.
			if (visited.Contains(c))
				continue;

			if (HasCycleDfs(c))
				return true;

			// Append the current post-order path string to the lexico order string builder.
			lexicoOrderSB.Append(currentPostOrderPathSB.ToString());

			// Reset the post-order path string builder.
			currentPostOrderPathSB.Clear();
		}

		// Set the out parameter.
		lexicoOrder = new string(lexicoOrderSB.ToString().Reverse().ToArray());

		// No cycles found.
		return false;
	}
}
