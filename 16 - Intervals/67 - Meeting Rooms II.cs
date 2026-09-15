// https://neetcode.io/problems/meeting-schedule-ii/

/**
 * Definition of Interval:
 * public class Interval {
 *     public int start, end;
 *     public Interval(int start, int end) {
 *         this.start = start;
 *         this.end = end;
 *     }
 * }
 */

public class Solution {
	public int MinMeetingRooms(List<Interval> intervals) {
		// Create 2 lists - one of start times, one of end times.
		List<int> starts = new();
		List<int> ends = new();
		
		foreach (var i in intervals)
		{
			starts.Add(i.start);
			ends.Add(i.end);
		}
		
		// Sort both lists in ascending order.
		starts.Sort((a, b) => a.CompareTo(b));
		ends.Sort((a, b) => a.CompareTo(b));
		
		// Create a pointer for each list.
		int s = 0;
		int e = 0;
		
		// Track the current number of concurrent meetings, as well as the maximum concurrent meetings.
		int count = 0;
		int max = 0;
		
		// Loop until one of our pointers goes OOB.
		while (s < intervals.Count && e < intervals.Count)
		{
			// If this start time is before the current end time, then we have another overlapping meeting.
			if (starts[s] < ends[e])
			{
				s++;
				count++;
				
				// Update max concurrent meetings, if appropriate.
				if (count > max)
				{
					max = count;
				}
			}
			// Otherwise, move to the next end time. Decrement the number of meetings (as our last meeting ended).
			else
			{
				e++;
				count--;
			}
		}
		
		return max;
	}
}
