#include <stdio.h>
#include <stdlib.h>
#include <stdbool.h>

bool itemInArray(int item, int *array, int arraySize)
{
    for (int i = 0; i < arraySize; i++)
    {
        if (array[i] == item)
        {
            return true;
        }
    }
    return false;
}

void iterateNode(
    int **graph, 
    int graphSize, 
    int *graphColSize, 
    int node, 
    int *visited, 
    int indexOfVisited
)
{
    for (int i = 0; i < *graphColSize; i++)
    {
    }
}

int *eventualSafeNodes(int **graph, int graphSize, int *graphColSize, int *returnSize)
{
    int *safeNodes = malloc(sizeof(int) * *returnSize);
    ;
    int indexOfSafeNodes = 0;

    int *visited = malloc(sizeof(int) * graphSize);
    int indexOfVisited = 0;

    // for each node
    for (int i = 0; i < graphSize; i++)
    {
        visited[indexOfVisited] = i;
        indexOfVisited++;

        // for each path
        for (int j = 0; j < *graphColSize; j++)
        {
            if (!graph[i][j])
            {
                continue;
            }
            else
            {
                printf("%d ", graph[i][j]);
            }
        }
        printf("\n");
    }

    free(visited);

    return safeNodes;
}

int main()
{
    int graphSize = 6;
    int graphColSize = 2;
    int returnSize = 4;

    // Define the number of rows
    int rows = 7;

    // Create an array to store the size of each row
    int row_sizes[] = {2, 2, 1, 1, 2, 0, 0};

    // Allocate memory for the array of pointers
    int **graph = malloc(rows * sizeof(int *));

    // Define the values for each row
    int values[][2] = {
        {1, 2}, // Row 0
        {2, 3}, // Row 1
        {5},    // Row 2
        {0},    // Row 3
        {4, 5}, // Row 4
        {},     // Row 5 (empty)
        {}      // Row 6 (empty)
    };

    // Allocate memory and initialize each row
    for (int i = 0; i < rows; i++)
    {
        if (row_sizes[i] > 0)
        {
            graph[i] = malloc(row_sizes[i] * sizeof(int));
            for (int j = 0; j < row_sizes[i]; j++)
            {
                graph[i][j] = values[i][j];
            }
        }
        else
        {
            graph[i] = NULL; // Empty row
        }
    }

    int *safeNodes = eventualSafeNodes(graph, graphSize, &graphColSize, &returnSize);

    for (int i = 0; i < returnSize; i++)
    {
        printf("%d\n", safeNodes[i]);
    }

    free(safeNodes);
}