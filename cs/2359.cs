
namespace LeetCode;

public static class Solution2359
{
    public class Response
    {
        public bool HasValue { get; set; }
        public int Value { get; set; }
    }

    public static Response GetValueFromIndex(int[] edges, int index)
    {
        if (index >= 0 && index < edges.Length)
        {
            return new Response()
            {
                HasValue = true,
                Value = edges[index]
            };
        }

        return new Response()
        {
            HasValue = false,
            Value = 0
        };
    }

    public static int ClosestMeetingNode(int[] edges, int node1, int node2)
    {
        // Node, distance
        Dictionary<int, int> distanceFromNode1 = [];
        Dictionary<int, int> distanceFromNode2 = [];

        for (int i = 0; i < edges.Length; i++)
        {
            if (i == node1 || i == node2)
            {
                if (i == node1)
                {
                    distanceFromNode1.Add(i, 0);
                }

                if (i == node2)
                {
                    distanceFromNode2.Add(i, 0);
                }

                continue;
            }

            int counter1 = -1;
            int tempI1 = i;

            // for node1
            for (int j = 0; j < edges.Length; j++)
            {
                var response = GetValueFromIndex(edges, tempI1);

                if (!response.HasValue)
                {
                    break;
                }

                if (response.Value != node1)
                {
                    tempI1 = response.Value;
                }
                else
                {
                    counter1 = j;
                    distanceFromNode1.Add(tempI1, counter1);
                    break;
                }
            }

            int counter2 = 0;
            int tempI2 = i;

            //for node2
            for (int j = 0; j < edges.Length; j++)
            {
                var response = GetValueFromIndex(edges, tempI2);

                if (!response.HasValue)
                {
                    break;
                }

                if (response.Value != node1)
                {
                    tempI2 = response.Value;
                }
                else
                {
                    counter2 = j;
                    distanceFromNode2.Add(tempI2, counter2);
                    break;
                }
            }
        }

        Console.WriteLine("================================================");
        foreach (var kvp in distanceFromNode1)
        {
            Console.WriteLine($"NODE: {kvp.Key}; Distance: {kvp.Value}");
        }
        Console.WriteLine("================================================");

        Console.WriteLine("================================================");
        foreach (var kvp in distanceFromNode2)
        {
            Console.WriteLine($"NODE: {kvp.Key}; Distance: {kvp.Value}");
        }
        Console.WriteLine("================================================");
        return -1;
    }
}