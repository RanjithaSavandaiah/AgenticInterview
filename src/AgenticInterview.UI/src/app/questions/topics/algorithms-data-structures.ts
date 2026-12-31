import type { QuestionTopic } from '../question.model';

const topic: QuestionTopic = {
  slug: 'algorithms-data-structures',
  title: 'Algorithms and data structures',
  description:
    'Coding interview questions with worked C# answers: hash tables, binary search, sliding window, breadth-first search, heaps, dynamic programming and an LRU cache.',
  introduction: `<p>In a coding interview, the interviewer watches how you get to the solution. A typical session has one or two problems and about 45 minutes. A good order is: repeat the problem in your own words, ask about input size and special cases, describe a simple solution, improve it, write the code, and test it by hand.</p>
<p>Start with the simple solution even if it is slow. It shows that you understood the task, and it gives you something to improve. Then ask which work is repeated. Many better solutions store something, such as a set of seen values, so that the work is done only once.</p>
<p>You do not need to memorize hundreds of problems. Learn a small group of patterns well: hash lookup, binary search, two pointers, graph search, heaps and dynamic programming. For each one, practice saying why it is correct, not only how fast it is. The code below is C#, but the same ideas work in every language.</p>`,
  questions: [
    {
      id: 'hash-table-lookup',
      question: 'Why is a lookup in a Dictionary usually O(1), and when is it not?',
      level: 'Junior',
      lookingFor: 'Whether you know how a hash table works inside and what it expects from its keys.',
      answer: `<p>A dictionary calculates where the key should be, instead of searching for it. It calls <code>GetHashCode()</code> on the key, turns the number into a bucket index, and compares only the few entries in that bucket with <code>Equals</code>. The number of steps does not depend on how many items are stored, as long as the keys are spread well.</p>
<p>If many keys land in the same bucket, the dictionary must compare them one by one. In the worst case, a lookup is O(n). A bad hash function can cause this:</p>
<pre><code>public sealed class ProductKey(string code) : IEquatable&lt;ProductKey&gt;
{
    public string Code { get; } = code;

    public bool Equals(ProductKey? other) =&gt; other is not null &amp;&amp; Code == other.Code;
    public override bool Equals(object? obj) =&gt; Equals(obj as ProductKey);

    public override int GetHashCode() =&gt; 1; // legal, but every key collides
}</code></pre>
<p>The correct version returns <code>Code.GetHashCode()</code>. Two equal keys must always have the same hash code. A key must also not change while it is in the dictionary. Otherwise, the dictionary looks in the wrong bucket and does not find it. A record with read-only properties is a safe choice.</p>
<p>Adding an item is O(1) on average, but sometimes the table grows and all entries move. A dictionary also uses more memory than a list and has no sorted order. For ten items, a simple list can be just as fast.</p>`,
      followUps: [
        'When would you use a SortedDictionary instead?',
        'Two objects have the same hash code. Are they equal?',
        'What happens if two threads write to the same Dictionary?',
      ],
    },
    {
      id: 'first-repeated-id',
      question:
        'Given a list of user IDs from a log, return the first ID that appears for the second time. How do you improve the simple solution?',
      level: 'Junior',
      lookingFor: 'Whether you can start with a simple solution, name its cost and trade memory for time.',
      answer: `<p>First I would clarify the result. For <code>5, 3, 8, 3, 5</code> the answer is 3, because the second 3 comes before the second 5.</p>
<p>The simple solution takes each ID and looks through all earlier IDs. It needs no extra memory, but it does about n²/2 comparisons, so it is O(n²). For one million log entries that is far too slow.</p>
<p>The repeated work is the question "Have I seen this ID before?". A <code>HashSet</code> answers it in O(1) on average:</p>
<pre><code>static int? FirstRepeated(IEnumerable&lt;int&gt; ids)
{
    var seen = new HashSet&lt;int&gt;();

    foreach (var id in ids)
    {
        if (!seen.Add(id))
            return id;
    }

    return null;
}</code></pre>
<p><code>Add</code> returns <code>false</code> if the value is already in the set, so I need only one call. The time is O(n), and the memory is O(n) in the worst case, when no ID repeats. The method returns <code>null</code> for an empty list or a list without a repeat.</p>
<p>It also works for a stream, because it reads each ID once and stops early. The limit is memory. If the log has billions of different IDs, the set may not fit. Then I could split the IDs by hash into several files and process each file alone, but I would have to keep the original position to find the first repeat.</p>`,
      followUps: [
        'How would you return the first ID that never repeats?',
        'What changes if the list is already sorted?',
        'How would you detect a repeat only within the last 1,000 entries?',
      ],
    },
    {
      id: 'binary-search-boundary',
      question:
        'Find the first position in a sorted array whose value is at least the target. How do you write the binary search without off-by-one errors?',
      level: 'Mid',
      lookingFor: 'Whether you can define an invariant and use it to write correct loop boundaries.',
      answer: `<p>I would search for a boundary, not for a value. All positions to the left contain values smaller than the target, and all positions from the answer onward contain values that are large enough.</p>
<pre><code>static int LowerBound(int[] sorted, int target)
{
    int low = 0;
    int high = sorted.Length;

    while (low &lt; high)
    {
        int mid = low + (high - low) / 2;

        if (sorted[mid] &lt; target)
            low = mid + 1;
        else
            high = mid;
    }

    return low;
}</code></pre>
<p>I keep one rule true in every round: everything before <code>low</code> is too small, and everything from <code>high</code> on is large enough. If <code>sorted[mid]</code> is too small, the answer is after <code>mid</code>. If not, <code>mid</code> itself may be the answer, so I keep it. The range gets smaller each time, so the loop ends, and then <code>low</code> is the boundary.</p>
<p>For <code>[2, 4, 4, 7]</code> and target 4, the result is 1. For target 9 it is 4, the length of the array, which means that no value is large enough. The caller must check this before reading the position.</p>
<p>The time is O(log n), so one million items need about 20 steps. The calculation of <code>mid</code> avoids an overflow of <code>low + high</code> in very large arrays. The method needs sorted data. If I search only once in unsorted data, a simple scan is cheaper than sorting first.</p>`,
      followUps: [
        'How do you use this method to count how often a value appears?',
        'How could you find the smallest server capacity that finishes a job in time with the same idea?',
        'What changes for a sorted array that was rotated?',
      ],
    },
    {
      id: 'longest-unique-substring',
      question:
        'Find the length of the longest part of a string that contains no repeated character. How do you do it in one pass?',
      level: 'Mid',
      lookingFor: 'Whether you can use a sliding window and explain why its left edge never moves back.',
      answer: `<p>I would use a sliding window: a start and an end position with only different characters between them. The end moves one step at a time. When the new character is already in the window, the start jumps behind its last position.</p>
<pre><code>static int LongestUnique(string text)
{
    var lastSeen = new Dictionary&lt;char, int&gt;();
    int start = 0;
    int best = 0;

    for (int end = 0; end &lt; text.Length; end++)
    {
        if (lastSeen.TryGetValue(text[end], out int previous) &amp;&amp; previous &gt;= start)
            start = previous + 1;

        lastSeen[text[end]] = end;
        best = Math.Max(best, end - start + 1);
    }

    return best;
}</code></pre>
<p>The condition <code>previous &gt;= start</code> is easy to forget. In <code>"abba"</code>, the last <code>a</code> was seen at position 0, but the window already starts at 2. Without the check, the start would move back to 1 and include <code>b</code> twice. The correct result is 2.</p>
<p>Checking every possible substring takes at least O(n²). The window is O(n), because every character is handled once. The memory depends on the number of different characters, not on the text length.</p>
<p>The pattern works because a window with a repeat stays invalid when it grows. So I never need to go back to an older start. One limit is that <code>char</code> in C# is a UTF-16 unit. An emoji uses two or more of them. If the task is about visible characters, I would first split the text into text elements.</p>`,
      followUps: [
        'How would you return the substring itself instead of its length?',
        'How do you change the solution to allow at most two different characters?',
        'For which problems does a sliding window not work?',
      ],
    },
    {
      id: 'shortest-path-in-grid',
      question:
        'A robot moves in a grid with walls, one cell up, down, left or right. How do you find the smallest number of steps to a target?',
      level: 'Mid',
      lookingFor:
        'Whether you recognize a graph problem and can explain why breadth-first search gives the shortest path.',
      answer: `<p>I would treat the grid as a graph and use breadth-first search. Each free cell is a node, and each allowed move is an edge with cost 1. The search visits all cells at distance 1, then all at distance 2, and so on. So the first time it reaches the target, the path is the shortest.</p>
<pre><code>static int ShortestPath(bool[,] wall, (int Row, int Col) start, (int Row, int Col) target)
{
    int rows = wall.GetLength(0), cols = wall.GetLength(1);
    var visited = new bool[rows, cols];
    var queue = new Queue&lt;(int Row, int Col, int Steps)&gt;();
    (int Row, int Col)[] moves = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    queue.Enqueue((start.Row, start.Col, 0));
    visited[start.Row, start.Col] = true;

    while (queue.TryDequeue(out var cell))
    {
        if ((cell.Row, cell.Col) == target)
            return cell.Steps;

        foreach (var move in moves)
        {
            int row = cell.Row + move.Row, col = cell.Col + move.Col;
            if (row &lt; 0 || row &gt;= rows || col &lt; 0 || col &gt;= cols) continue;
            if (wall[row, col] || visited[row, col]) continue;

            visited[row, col] = true;
            queue.Enqueue((row, col, cell.Steps + 1));
        }
    }

    return -1;
}</code></pre>
<p>I mark a cell when I add it to the queue, not when I take it out. Otherwise, the same cell can enter the queue several times.</p>
<p>Time and memory are O(rows × columns). Depth-first search also finds a path, but the first path it finds may be a long one. If moves have different costs, for example mud is slower, breadth-first search is no longer correct. Then I would use Dijkstra's algorithm with a priority queue.</p>
<p>I assume that the start and the target are free cells inside the grid. I would confirm this with the interviewer.</p>`,
      followUps: [
        'How would you return the path and not only its length?',
        'The robot may break one wall. What must the visited state contain now?',
        'How could A* reduce the number of visited cells?',
      ],
    },
    {
      id: 'top-k-words',
      question: 'Return the k most frequent words in a large text. Why might a heap be better than sorting all words?',
      level: 'Mid',
      lookingFor: 'Whether you can combine two data structures and compare solutions by their real cost.',
      answer: `<p>I would count the words with a dictionary and then keep only the best k in a min-heap. Sorting all different words does more work than needed, because I never use the order of the rest.</p>
<pre><code>static List&lt;string&gt; TopWords(IEnumerable&lt;string&gt; words, int k)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(k);

    var counts = new Dictionary&lt;string, int&gt;();
    foreach (var word in words)
        counts[word] = counts.GetValueOrDefault(word) + 1;

    var heap = new PriorityQueue&lt;string, int&gt;();
    foreach (var (word, count) in counts)
    {
        if (heap.Count &lt; k)
            heap.Enqueue(word, count);
        else
            heap.EnqueueDequeue(word, count);
    }

    var result = new List&lt;string&gt;();
    while (heap.TryDequeue(out var word, out _))
        result.Add(word);

    result.Reverse();
    return result;
}</code></pre>
<p>It sounds strange to use a min-heap for the largest values. But the smallest of my k candidates is the one I must remove when a better word arrives, and a min-heap gives me exactly that one.</p>
<p>With n words and m different words, counting is O(n) and the heap part is O(m log k). Sorting would be O(m log m). For a few thousand different words, the difference is not important, and a sort is easier to read. The heap helps when m is large and k is small.</p>
<p>Words with the same count come out in no fixed order. If the result must be stable, I would add the word itself to the priority. I would also ask whether "The" and "the" are the same word.</p>`,
      followUps: [
        'How would you make ties appear in alphabetical order?',
        'The text is spread over 20 machines. How do you combine the results?',
        'How would you keep the top 10 of the last hour in a live stream?',
      ],
    },
    {
      id: 'minimum-coins',
      question:
        'Given coin values and an amount, find the smallest number of coins. Why does taking the largest coin first fail?',
      level: 'Senior',
      lookingFor:
        'Whether you can disprove a greedy idea and build a dynamic programming solution from a clear definition.',
      answer: `<p>Taking the largest coin first can block a better combination. With coins 1, 3 and 4 and the amount 6, it takes 4, 1 and 1, which is three coins. The best answer is 3 and 3.</p>
<p>So I define a smaller problem: <code>best[a]</code> is the smallest number of coins for the amount <code>a</code>. The last coin in the best solution has some value <code>c</code>. Before it, I needed <code>best[a - c]</code> coins. I try every coin and keep the minimum.</p>
<pre><code>static int MinCoins(int[] coins, int amount)
{
    var best = new int[amount + 1];
    Array.Fill(best, int.MaxValue);
    best[0] = 0;

    for (int a = 1; a &lt;= amount; a++)
    {
        foreach (int coin in coins)
        {
            if (coin &lt;= a &amp;&amp; best[a - coin] != int.MaxValue)
                best[a] = Math.Min(best[a], best[a - coin] + 1);
        }
    }

    return best[amount] == int.MaxValue ? -1 : best[amount];
}</code></pre>
<p>I assume positive coin values and an amount of zero or more. The check for <code>int.MaxValue</code> skips amounts that cannot be reached and prevents an overflow. The result is -1 if there is no solution.</p>
<p>The time is O(amount × number of coins), and the memory is O(amount). A plain recursive version would solve the same small amounts again and again and grow exponentially.</p>
<p>The cost depends on the size of the amount, not only on the number of coins. For an amount in the billions, this table is too large. For many real currencies, the greedy method is correct and much faster, but I would have to prove that for the given coins.</p>`,
      followUps: [
        'How would you return which coins were used?',
        'How do you count the number of different combinations instead?',
        'What changes if each coin can be used only once?',
      ],
    },
    {
      id: 'lru-cache',
      question:
        'Design a cache with a fixed capacity that removes the least recently used item. Reading and writing must be O(1).',
      level: 'Senior',
      lookingFor: 'Whether you can combine data structures, keep them consistent and discuss use in a real service.',
      answer: `<p>I would combine a dictionary with a doubly linked list. The dictionary finds an entry in O(1). The list keeps the order of use, with the newest entry at the front. Neither structure can do both jobs alone.</p>
<pre><code>public sealed class LruCache&lt;TKey, TValue&gt;(int capacity) where TKey : notnull
{
    private readonly int _capacity = capacity &gt; 0
        ? capacity
        : throw new ArgumentOutOfRangeException(nameof(capacity));
    private readonly Dictionary&lt;TKey, LinkedListNode&lt;(TKey Key, TValue Value)&gt;&gt; _nodes = [];
    private readonly LinkedList&lt;(TKey Key, TValue Value)&gt; _order = [];

    public bool TryGet(TKey key, out TValue? value)
    {
        if (!_nodes.TryGetValue(key, out var node))
        {
            value = default;
            return false;
        }

        _order.Remove(node);
        _order.AddFirst(node);
        value = node.Value.Value;
        return true;
    }

    public void Set(TKey key, TValue value)
    {
        if (_nodes.Remove(key, out var existing))
        {
            _order.Remove(existing);
        }
        else if (_nodes.Count == _capacity)
        {
            var oldest = _order.Last!;
            _order.RemoveLast();
            _nodes.Remove(oldest.Value.Key);
        }

        _nodes[key] = _order.AddFirst((key, value));
    }
}</code></pre>
<p>Each list entry also stores its key. When I remove the oldest entry, I need the key to delete it from the dictionary. Removing a node is O(1) because I already have the node and do not search for it.</p>
<p>This class is not thread safe. Even <code>TryGet</code> changes the list, so a lock that allows parallel readers would not be enough. I would start with one simple lock and measure it.</p>
<p>In a real .NET service, I would first consider <code>MemoryCache</code> or <code>HybridCache</code>, because expiry and size limits are already solved there. Least recently used is also not always the best rule. One large scan through old data can push out all the useful entries.</p>`,
      followUps: [
        'How would you add an expiry time to each entry?',
        'How would you reduce waiting when many threads use the cache?',
        'How does a least frequently used cache differ, and when is it better?',
      ],
    },
  ],
  mistakes: [
    'Starting to write code before asking about input size, empty input, duplicates and negative values.',
    'Staying silent for several minutes. The interviewer can only help if you say what you are trying.',
    'Naming a time complexity without saying what n is, or forgetting the memory cost.',
    'Saying that the code is finished without running one normal case and one edge case by hand.',
    'Recognizing a known problem and repeating a memorized solution that does not fit the changed requirement.',
    'Defending a wrong solution after the interviewer gives a counterexample, instead of using it to find the error.',
  ],
};

export default topic;
