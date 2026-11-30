using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuncipalServicesApp_ST10088764_PROG7312
{
    public class TreeNode
    {
        public ServiceRequest Data { get; set; }
        public TreeNode Left { get; set; }
        public TreeNode Right { get; set; }

        public TreeNode(ServiceRequest data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }

    public class BinarySearchTree
    {
        private TreeNode root;

        public void Insert(ServiceRequest data)
        {
            root = InsertRecursive(root, data);
        }

        private TreeNode InsertRecursive(TreeNode node, ServiceRequest data)
        {
            if (node == null)
                return new TreeNode(data);

            if (data.RequestID < node.Data.RequestID)
                node.Left = InsertRecursive(node.Left, data);
            else if (data.RequestID > node.Data.RequestID)
                node.Right = InsertRecursive(node.Right, data);

            return node;
        }

        public ServiceRequest Search(int requestID)
        {
            return SearchRecursive(root, requestID);
        }

        private ServiceRequest SearchRecursive(TreeNode node, int requestID)
        {
            if (node == null) return null;

            if (requestID == node.Data.RequestID) return node.Data;
            if (requestID < node.Data.RequestID) return SearchRecursive(node.Left, requestID);

            return SearchRecursive(node.Right, requestID);
        }
    }

}
