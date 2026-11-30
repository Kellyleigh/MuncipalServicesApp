using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace MuncipalServicesApp_ST10088764_PROG7312
{
    public partial class ServiceRequestStatusForm : Form
    {
        private BinarySearchTree bst = new BinarySearchTree();
        private AVLTree serviceRequestTree = new AVLTree();
        private PriorityQueue<ServiceRequest> priorityQueue = new PriorityQueue<ServiceRequest>();
        private ServiceRequestGraph dependencyGraph = new ServiceRequestGraph();
        private MST serviceRequestMST;

        // Initialize the serviceRequests list with some data
        List<ServiceRequest> serviceRequests = new List<ServiceRequest>
            {
                new ServiceRequest(1, "Road Repair", "Pending", new DateTime(2024, 10, 15)),
                new ServiceRequest(2, "Water Line Fix", "In Progress", new DateTime(2024, 10, 11)),
                new ServiceRequest(3, "Power Outage", "Completed", new DateTime(2024, 10, 25))
            };



        public ServiceRequestStatusForm()
        {
            InitializeComponent();

            this.FormClosing += ServiceRequestsForm_FormClosing;

            try
            {
                foreach (var request in serviceRequests)
                {
                    serviceRequestTree.Insert(request); // Make sure Insert is implemented to add to AVLTree
                }

                DisplayAllRequests(serviceRequests, dgvRequests);
                pbRequestGraph.Paint += new PaintEventHandler(PictureBoxDependencies_Paint);
                LoadGraphData();  // Populate graph data on form load or refresh

                // Handle search button click
                btnSearch.Click += (s, e) =>
                {
                    int requestId;
                    if (string.IsNullOrWhiteSpace(tbSearch.Text) || !int.TryParse(tbSearch.Text, out requestId))
                    {
                        MessageBox.Show("Please enter a valid request ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // Exit if input is invalid
                    }

                    var request = serviceRequestTree.Search(requestId);
                    if (request != null)
                    {
                        DisplayRequest(requestId, dgvRequests);
                    }
                    else
                    {
                        MessageBox.Show("Service request not found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvRequests.DataSource = new List<ServiceRequest>(); // Clear DataGridView if no match
                    }
                };
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

            private void AddServiceRequest(ServiceRequest request)
        {
            int priority = GetRequestPriority(request); // Assume this method determines the priority
            priorityQueue.Enqueue(request, priority);
        }

        private void ProcessRequests()
        {
            while (!priorityQueue.IsEmpty)
            {
                ServiceRequest nextRequest = priorityQueue.Dequeue();
            }
        }

        private int GetRequestPriority(ServiceRequest request)
        {
            return request.Status == "High" ? 2 : 1; // Higher number for higher priority
        }
       
        private void DisplayRequest(int requestID, DataGridView dgv)
        {
            var request = serviceRequestTree.Search(requestID);
            dgv.DataSource = request != null ? new List<ServiceRequest> { request } : new List<ServiceRequest>();
        }


        // Method to display all service requests in the DataGridView
        public void DisplayAllRequests(List<ServiceRequest> requests, DataGridView dataGridView)
        {
            dataGridView.DataSource = requests;
        }


        private void ShowDependencies(int requestId)
        {
            var dependencies = dependencyGraph.GetRequestDependencies(requestId);
        }

        // Load sample data and set dependencies between requests
        private void LoadGraphData()
        {
            // Add service requests
            ServiceRequest req1 = new ServiceRequest(1, "Road Repair", "Pending", new DateTime(2024, 10, 15));
            ServiceRequest req2 = new ServiceRequest(2, "Water Line Fix", "In Progress", new DateTime(2024, 10, 11));
            ServiceRequest req3 = new ServiceRequest(3, "Power Outage", "Completed", new DateTime(2024, 10, 25));

            dependencyGraph.AddRequest(req1);
            dependencyGraph.AddRequest(req2);
            dependencyGraph.AddRequest(req3);

            // Add dependencies (example: req2 depends on req1 completion)
            dependencyGraph.AddDependency(req1.RequestID, req2.RequestID);
            dependencyGraph.AddDependency(req2.RequestID, req3.RequestID);

            // Redraw graph
            pbRequestGraph.Invalidate();
        }

        // Paint event for the PictureBox
        private void PictureBoxDependencies_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Dictionary<int, Point> nodePositions = new Dictionary<int, Point>(); // Track node locations to draw edges

            int x = 50, y = 50; // Starting coordinates for node placement

            // Draw nodes (service requests)
            foreach (var requestId in dependencyGraph.GetAllRequestIds())
            {
                // Position each node and save location
                Point nodePosition = new Point(x, y);
                nodePositions[requestId] = nodePosition;

                // Draw node circle
                g.FillEllipse(Brushes.LightBlue, nodePosition.X, nodePosition.Y, 30, 30);
                g.DrawString(requestId.ToString(), this.Font, Brushes.Black, nodePosition);

                // Adjust coordinates for the next node
                x += 100;
                if (x > pbRequestGraph.Width - 100)
                {
                    x = 50;
                    y += 100;
                }
            }

            // Draw edges (dependencies) between nodes
            foreach (var requestId in dependencyGraph.GetAllRequestIds())
            {
                foreach (int dependentId in dependencyGraph.GetDependencies(requestId))
                {
                    if (nodePositions.ContainsKey(dependentId))
                    {
                        Point start = nodePositions[requestId];
                        Point end = nodePositions[dependentId];
                        g.DrawLine(Pens.Black, start.X + 15, start.Y + 15, end.X + 15, end.Y + 15); // Draw edge line
                    }
                }
            }
        }

       

        //Ensures the application actually closes when the big red X is pressed.
        private void ServiceRequestsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            DisplayAllRequests(serviceRequests, dgvRequests);
            pbRequestGraph.Paint += new PaintEventHandler(PictureBoxDependencies_Paint);
            LoadGraphData();  // Populate graph data on form load or refresh
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //Allows the user the option to not exit if they pressed the button by mistake
            if (MessageBox.Show("Are you sure you want to exit the app?", "Munciple Services App", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Environment.Exit(0);
            }
            else
            {
                this.Show();
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            //Creating object of MainMenuForm
            mainMenuForm mm = new mainMenuForm();

            //Ensures resources are freed to allow the app to run better
            this.Hide();
            mm.Show();
        }
    }
}
