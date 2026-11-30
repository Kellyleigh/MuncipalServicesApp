using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuncipalServicesApp_ST10088764_PROG7312
{
    public class ServiceRequestGraph
    {
        private Dictionary<int, List<int>> adjacencyList = new Dictionary<int, List<int>>();


        public void AddRequest(ServiceRequest request)
        {
            if (!adjacencyList.ContainsKey(request.RequestID))
                adjacencyList[request.RequestID] = new List<int>();
        }

        public void AddDependency(int fromRequestId, int toRequestId)
        {
            if (adjacencyList.ContainsKey(fromRequestId))
                adjacencyList[fromRequestId].Add(toRequestId);
        }

        public List<int> GetDependencies(int requestId)
        {
            return adjacencyList.ContainsKey(requestId) ? adjacencyList[requestId] : null;
        }

        public List<int> GetRequestDependencies(int startRequestId)
        {
            List<int> visited = new List<int>();
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(startRequestId);

            while (queue.Count > 0)
            {
                int requestId = queue.Dequeue();
                visited.Add(requestId);

                foreach (int neighbor in adjacencyList[requestId])
                    if (!visited.Contains(neighbor))
                        queue.Enqueue(neighbor);
            }
            return visited;
        }

    // Get all request IDs in the graph
    public List<int> GetAllRequestIds()
        {
            return new List<int>(adjacencyList.Keys);
        }
    }
}
