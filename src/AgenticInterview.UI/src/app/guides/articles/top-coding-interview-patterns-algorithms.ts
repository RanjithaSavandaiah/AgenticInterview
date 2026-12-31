import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'how-to-use-patterns',
      title: 'How patterns help, and where they do not',
      html: `
        <p>Most coding interview tasks are variations of a few ideas. If you recognize the idea, you can spend your time on details and conversation instead of searching in the dark. The patterns below cover a large part of what is asked for general developer roles.</p>
        <p>Learn them in this order: read the signal, understand the example, close the page, write the code yourself, then explain it aloud. Ten problems you understand are worth more than a hundred you have only seen.</p>
        <p>A pattern is a starting point, not an answer. Always say why it fits: "The array is sorted, so I can move two pointers instead of comparing every pair." How to talk while you code is a topic of its own: see <a href="/guides/live-coding-interview-communication">thinking aloud in a live coding interview</a>.</p>
      `,
    },
    {
      id: 'hash-map-and-two-pointers',
      title: 'Hash map and two pointers',
      html: `
        <p><strong>Signal for a hash map:</strong> you need to know whether you have seen something before, or how often. It trades memory for time.</p>
        <p>Task: find two different positions whose numbers add up to a target.</p>
        <pre><code>static (int, int)? FindPair(int[] numbers, int target)
{
    var positions = new Dictionary&lt;int, int&gt;();
    for (var i = 0; i &lt; numbers.Length; i++)
    {
        if (positions.TryGetValue(target - numbers[i], out var earlier))
        {
            return (earlier, i);
        }

        positions[numbers[i]] = i;
    }

    return null;
}</code></pre>
        <p>Time O(n), memory O(n). <strong>Typical mistake:</strong> adding the number before looking for its partner. With target 6, the number 3 would then find itself.</p>
        <p><strong>Signal for two pointers:</strong> the input is sorted, or you compare from both ends. If the array of the task above were sorted, you would not need the dictionary: start with the first and the last number, move the left pointer when the sum is too small and the right one when it is too large. That needs O(1) memory.</p>
      `,
    },
    {
      id: 'sliding-window',
      title: 'Sliding window',
      html: `
        <p><strong>Signal:</strong> the task asks for the longest, shortest or best <em>contiguous</em> part of an array or text.</p>
        <p>Task: length of the longest part of a text without a repeated character.</p>
        <pre><code>static int LongestWithoutRepetition(string text)
{
    var lastSeen = new Dictionary&lt;char, int&gt;();
    var start = 0;
    var longest = 0;
    for (var end = 0; end &lt; text.Length; end++)
    {
        if (lastSeen.TryGetValue(text[end], out var previous) &amp;&amp; previous &gt;= start)
        {
            start = previous + 1;
        }

        lastSeen[text[end]] = end;
        longest = Math.Max(longest, end - start + 1);
    }

    return longest;
}</code></pre>
        <p>Time O(n). Each character is visited once, although it looks like a search for all parts. <strong>Typical mistake:</strong> forgetting <code>previous &gt;= start</code>. For "abba" the window would jump back to the left. Use exactly this text as a test.</p>
      `,
    },
    {
      id: 'binary-search',
      title: 'Binary search, also on the answer',
      html: `
        <p><strong>Signal:</strong> the input is sorted. The less obvious signal: you search for the smallest value that is <em>enough</em>, and every larger value is enough as well.</p>
        <p>Task: packages have to be shipped in the given order within a number of days. What is the smallest capacity per day?</p>
        <pre><code>static int SmallestCapacity(int[] weights, int days)
{
    var low = weights.Max();
    var high = weights.Sum();
    while (low &lt; high)
    {
        var middle = low + (high - low) / 2;
        if (DaysNeeded(weights, middle) &lt;= days)
        {
            high = middle;
        }
        else
        {
            low = middle + 1;
        }
    }

    return low;
}

static int DaysNeeded(int[] weights, int capacity)
{
    var days = 1;
    var load = 0;
    foreach (var weight in weights)
    {
        if (load + weight &gt; capacity)
        {
            days++;
            load = 0;
        }

        load += weight;
    }

    return days;
}</code></pre>
        <p>Time O(n log s), where s is the sum of all weights. <strong>Typical mistake:</strong> an endless loop because of <code>low = middle</code>. Check with two values that the range becomes smaller in both branches.</p>
      `,
    },
    {
      id: 'bfs-and-dfs',
      title: 'Breadth-first and depth-first search',
      html: `
        <p><strong>Signal:</strong> things are connected, such as friends, rooms, pages or cells of a grid. Use breadth-first search for the shortest way when every step costs the same. Use depth-first search to explore everything that belongs together.</p>
        <p>Task: smallest number of steps through a grid from the top left to the bottom right. 0 is free, 1 is a wall.</p>
        <pre><code>static int ShortestPath(int[][] grid)
{
    var (rows, columns) = (grid.Length, grid[0].Length);
    if (grid[0][0] == 1)
    {
        return -1;
    }

    var visited = new bool[rows, columns];
    var queue = new Queue&lt;(int Row, int Column, int Steps)&gt;();
    queue.Enqueue((0, 0, 0));
    visited[0, 0] = true;

    while (queue.TryDequeue(out var cell))
    {
        if (cell.Row == rows - 1 &amp;&amp; cell.Column == columns - 1)
        {
            return cell.Steps;
        }

        foreach (var (down, right) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
        {
            var (row, column) = (cell.Row + down, cell.Column + right);
            if (row &lt; 0 || row &gt;= rows || column &lt; 0 || column &gt;= columns
                || visited[row, column] || grid[row][column] == 1)
            {
                continue;
            }

            visited[row, column] = true;
            queue.Enqueue((row, column, cell.Steps + 1));
        }
    }

    return -1;
}</code></pre>
        <p>Time and memory O(rows × columns). <strong>Typical mistake:</strong> marking a cell when it is taken out of the queue instead of when it is put in. The same cell is then queued many times.</p>
      `,
    },
    {
      id: 'heap',
      title: 'Heap for "the k best"',
      html: `
        <p><strong>Signal:</strong> you need the k largest, smallest or most frequent items, or always the next item by priority. A heap gives you the smallest element at once and does not sort the rest.</p>
        <pre><code>static List&lt;string&gt; MostFrequent(IEnumerable&lt;string&gt; words, int k)
{
    var best = new PriorityQueue&lt;string, int&gt;();
    foreach (var (word, count) in words.CountBy(word =&gt; word))
    {
        best.Enqueue(word, count);
        if (best.Count &gt; k)
        {
            best.Dequeue();
        }
    }

    var result = new List&lt;string&gt;();
    while (best.TryDequeue(out var word, out _))
    {
        result.Add(word);
    }

    result.Reverse();
    return result;
}</code></pre>
        <p>With d different words, counting takes O(n) and the heap O(d log k). In C#, <code>PriorityQueue</code> returns the lowest priority first, so the queue always throws out the weakest candidate. <strong>Typical mistake:</strong> building the heap the wrong way round and keeping the k rarest words. Mention that words with the same count come out in no fixed order.</p>
      `,
    },
    {
      id: 'backtracking',
      title: 'Backtracking',
      html: `
        <p><strong>Signal:</strong> "all combinations", "all arrangements" or a puzzle with rules. You make a choice, go on, and take the choice back.</p>
        <pre><code>static List&lt;List&lt;int&gt;&gt; Subsets(int[] numbers)
{
    var result = new List&lt;List&lt;int&gt;&gt;();
    var current = new List&lt;int&gt;();
    Explore(0);
    return result;

    void Explore(int next)
    {
        result.Add([.. current]);
        for (var i = next; i &lt; numbers.Length; i++)
        {
            current.Add(numbers[i]);
            Explore(i + 1);
            current.RemoveAt(current.Count - 1);
        }
    }
}</code></pre>
        <p>There are 2ⁿ subsets, so no solution can be fast for large n. Say this before the interviewer asks. <strong>Typical mistake:</strong> adding <code>current</code> itself instead of a copy. At the end, all results would be the same empty list.</p>
      `,
    },
    {
      id: 'dynamic-programming',
      title: 'Dynamic programming',
      html: `
        <p><strong>Signal:</strong> you look for the best value or the number of ways, and the same smaller question comes up again and again. Do not start with a table. Start with one sentence: "The best result for x is the best of these smaller results, plus one step."</p>
        <p>Task: the smallest number of coins for an amount.</p>
        <pre><code>static int FewestCoins(int[] coins, int amount)
{
    var fewest = new int[amount + 1];
    for (var sum = 1; sum &lt;= amount; sum++)
    {
        fewest[sum] = int.MaxValue;
        foreach (var coin in coins)
        {
            if (coin &lt;= sum &amp;&amp; fewest[sum - coin] != int.MaxValue)
            {
                fewest[sum] = Math.Min(fewest[sum], fewest[sum - coin] + 1);
            }
        }
    }

    return fewest[amount] == int.MaxValue ? -1 : fewest[amount];
}</code></pre>
        <p>Time O(amount × coins). <strong>Typical mistake:</strong> always taking the largest coin first. With coins 1, 3 and 4 and the amount 6, that gives three coins (4 + 1 + 1), but two are enough (3 + 3). This small example is also a good way to explain why you need the table.</p>
      `,
    },
    {
      id: 'choosing-a-pattern',
      title: 'Choosing a pattern under pressure',
      html: `
        <table>
          <thead><tr><th>What you notice</th><th>Try first</th></tr></thead>
          <tbody>
            <tr><td>"Have I seen this?", "how many?"</td><td>Hash map</td></tr>
            <tr><td>Sorted input, pairs</td><td>Two pointers or binary search</td></tr>
            <tr><td>Longest or shortest contiguous part</td><td>Sliding window</td></tr>
            <tr><td>Smallest value that is enough</td><td>Binary search on the answer</td></tr>
            <tr><td>Fewest steps, connected items</td><td>Breadth-first search</td></tr>
            <tr><td>The k best</td><td>Heap</td></tr>
            <tr><td>All combinations</td><td>Backtracking</td></tr>
            <tr><td>Best value or number of ways</td><td>Dynamic programming</td></tr>
          </tbody>
        </table>
        <p>If nothing fits, write the simple solution first and say what makes it slow. The slow part often points to the pattern: a repeated search suggests a hash map, repeated calculations suggest dynamic programming.</p>
        <p>For practice, take one task per pattern this week. Set a timer for 25 minutes, speak aloud, and write three tests before you look at a solution: a normal case, the smallest input, and a case that would break a careless version.</p>
      `,
    },
  ],
};

export default guide;
