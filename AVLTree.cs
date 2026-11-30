using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuncipalServicesApp_ST10088764_PROG7312
{
    public class AVLTree
    {
        private class AVLNode
        {
            public ServiceRequest Data;
            public AVLNode Left, Right;
            public int Height;

            public AVLNode(ServiceRequest data)
            {
                Data = data;
                Height = 1;
            }
        }

        private AVLNode root;

        public void Insert(ServiceRequest data)
        {
            root = InsertRecursive(root, data);
        }

        private AVLNode InsertRecursive(AVLNode node, ServiceRequest data)
        {
            if (node == null)
                return new AVLNode(data);

            if (data.RequestID < node.Data.RequestID)
                node.Left = InsertRecursive(node.Left, data);
            else if (data.RequestID > node.Data.RequestID)
                node.Right = InsertRecursive(node.Right, data);

            node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
            return Balance(node);
        }

        private AVLNode Balance(AVLNode node)
        {
            int balance = GetBalance(node);

            if (balance > 1)
            {
                if (GetBalance(node.Left) < 0)
                    node.Left = RotateLeft(node.Left);

                return RotateRight(node);
            }

            if (balance < -1)
            {
                if (GetBalance(node.Right) > 0)
                    node.Right = RotateRight(node.Right);

                return RotateLeft(node);
            }

            return node;
        }

        private int GetHeight(AVLNode node) => node?.Height ?? 0;
        private int GetBalance(AVLNode node) => node == null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);

        private AVLNode RotateRight(AVLNode y)
        {
            AVLNode x = y.Left;
            AVLNode T2 = x.Right;

            x.Right = y;
            y.Left = T2;

            y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;
            x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;

            return x;
        }

        private AVLNode RotateLeft(AVLNode x)
        {
            AVLNode y = x.Right;
            AVLNode T2 = y.Left;

            y.Left = x;
            x.Right = T2;

            x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;
            y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;

            return y;
        }

        public ServiceRequest Search(int requestID)
        {
            return SearchRecursive(root, requestID);
        }

        private ServiceRequest SearchRecursive(AVLNode node, int requestID)
        {
            if (node == null) return null;

            if (requestID == node.Data.RequestID) return node.Data;
            if (requestID < node.Data.RequestID) return SearchRecursive(node.Left, requestID);

            return SearchRecursive(node.Right, requestID);
        }
    }
}
