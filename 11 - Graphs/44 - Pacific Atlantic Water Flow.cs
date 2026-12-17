public class Solution {
	// public static void Main()
	// {
	// 	int[][] heights1 = [[4,2,7,3,4],[7,4,6,4,7],[6,3,5,3,6]];
	// 	int[][] heights2 = [[1],[1]];
		
	// 	PacificAtlantic(heights1);
	// 	PacificAtlantic(heights2);
	// }
	
	// public static List<List<int>> PacificAtlantic(int[][] heights) {
	public List<List<int>> PacificAtlantic(int[][] heights) {
		// Set of nodes that connect to pacific ocean.
		HashSet<(int row, int col)> pacific = new();
		
		// Set of nodes that connect to atlantic ocean.
		HashSet<(int row, int col)> atlantic = new();
		
		int rows = heights.Length;
		int cols = heights[0].Length;
		
		
		// Initialize lists.
		// - Pacific is top and left.
		// - Atlantic is bottom and right.
		
		// For every row...
		for (int r=0; r<rows; r++)
		{
			// Add left-most cell to Pacific.
			pacific.Add((r, 0));
			
			// Add right-most cell to Atlantic.
			atlantic.Add((r, cols - 1));
		}
		
		// For every column...
		for (int c=0; c<cols; c++)
		{
			// Add top-most cell to Pacific.
			pacific.Add((0, c));
			
			// Add bottom-most cell to Atlantic.
			atlantic.Add((rows - 1, c));
		}
		
		// DFS search on all cells that reach the pacific.
		foreach (var cell in pacific.ToList())
		{
			DFS(
				cell,
				rows,
				cols,
				pacific
			);
		}

		// DFS search on all cells that reach the atlantic.
		foreach (var cell in atlantic.ToList())
		{
			DFS(
				cell,
				rows,
				cols,
				atlantic
			);
		}
		
		// Find the list of all cells in both sets and return it.
		return pacific
			.Intersect(atlantic)
			.Select(x => new List<int> { x.row, x.col })
			.ToList();
			
		// Recursively find all cells which have a path to the given ocean, starting from the given cell.
		void DFS(
			(int row, int col) cell,
			int rows,
			int cols,
			HashSet<(int row, int col)> flowsToOcean
		) {
			List<(int row, int col)> adjacentCells = GetUnvisitedAdjacentCells(
				cell.row,
				cell.col,
				rows,
				cols,
				flowsToOcean
			);
			
			foreach (var neighbor in adjacentCells)
			{
				// Skip visiting cells that are not at least as tall as the current cell.
				if (heights[neighbor.row][neighbor.col] < heights[cell.row][cell.col])
				{
					continue;
				}
				
				// Add this neighbor to the set of cells flowing to the ocean
				flowsToOcean.Add(neighbor);
				
				// Recurse on this neighbor
				DFS(
					neighbor,
					rows,
					cols,
					flowsToOcean
				);
			}
		}
		
		// Returns the orthogonal cells that are neither out-of-bounds nor visited.
		List<(int, int)> GetUnvisitedAdjacentCells(
			int r,
			int c,
			int rows,
			int cols,
			HashSet<(int, int)> visited
		) {
			
			// All possible neighbors.
			var allNeighbors = new List<(int row, int col)> {
				(r - 1, c),		// UP
				(r + 1, c),		// DOWN
				(r, c - 1),		// LEFT
				(r, c + 1)		// RIGHT
			};
			
			return allNeighbors
				// Only those that are in-bounds.
				.Where(cell => (cell.row >= 0 && cell.row < rows) && (cell.col >= 0 && cell.col < cols))
				// Only those that are unvisited.
				.Where(cell => !visited.Contains(cell))
				.ToList();
		}
	}
}