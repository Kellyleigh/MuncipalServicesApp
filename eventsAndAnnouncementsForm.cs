using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MuncipalServicesApp_ST10088764_PROG7312
{
    public partial class eventsAndAnnouncementsForm : Form
    {
        // Data structures for events
        private SortedDictionary<DateTime, List<EventsAndAnnouncements>> events;
        private Queue<EventsAndAnnouncements> recentEventsQueue;
        private HashSet<string> uniqueCategories;
        private Dictionary<string, int> searchCounts = new Dictionary<string, int>();


        EventsAndAnnouncements event1 = new EventsAndAnnouncements("Music Festival", new DateTime(2024, 10, 15), "Music and Art", "Bring your friends and enjoy a day of live music.", "Benoni");
        EventsAndAnnouncements event2 = new EventsAndAnnouncements("Tech Conference", new DateTime(2024, 10, 20), "Technology", "All the latest technology in one place.", "Sandton");
        EventsAndAnnouncements event3 = new EventsAndAnnouncements("Food Fair", new DateTime(2024, 10, 18), "Food", "Enjoy many different kinds of food from around the world.", "Benoni");
        EventsAndAnnouncements event4 = new EventsAndAnnouncements("Community Cleanup", new DateTime(2024, 11, 01), "Community", "Come help clean our parks.", "Kempton Park" );
        EventsAndAnnouncements event5 = new EventsAndAnnouncements("Local Farmers Market", new DateTime(2024, 12, 20), "Food", "Fresh produce right in your area!", "Pretoria");
        EventsAndAnnouncements event6 = new EventsAndAnnouncements("Art Exhibition", new DateTime(2024, 10, 25), "Music and Art", "New and upcoming artist reveal their work.", "Pretoria");
        EventsAndAnnouncements event7 = new EventsAndAnnouncements("AWS Event", new DateTime(2024, 11, 05), "Technology", "Come explore everything to do with Amazon Web Services.", "Sandton");
        EventsAndAnnouncements event8 = new EventsAndAnnouncements("Fashion Show", new DateTime(2024, 12, 10), "Fashion", "Local fashion designers show off their latest collections", "Sandton");

        public eventsAndAnnouncementsForm()
        {
            InitializeComponent();

            LoadEvents();

            this.FormClosing += eventsAndAnnouncementsForm_FormClosing;
        }

        private void LoadEvents()
        {
            events = new SortedDictionary<DateTime, List<EventsAndAnnouncements>>();
            recentEventsQueue = new Queue<EventsAndAnnouncements>(10); //store last 10 events for quick access
            uniqueCategories = new HashSet<string>();

            AddEvent(event1);
            AddEvent(event2);
            AddEvent(event3);
            AddEvent(event4);
            AddEvent(event5);
            AddEvent(event6);
            AddEvent(event7);
            AddEvent(event8);

            DisplayEvents();
        }

        private void AddEvent(EventsAndAnnouncements newEvent)
        {
            if (!events.ContainsKey(newEvent.Date))
            {
                events[newEvent.Date] = new List<EventsAndAnnouncements>();
            }
            events[newEvent.Date].Add(newEvent);
            recentEventsQueue.Enqueue(newEvent);

            if (recentEventsQueue.Count >= 15) 
            {
                recentEventsQueue.Dequeue();

                uniqueCategories.Add(newEvent.Category);
            }
        }

        private void DisplayEvents()
        {
            
            dgvEventsAndAnnouncements.DataSource = events.SelectMany(e => e.Value).ToList();
        }

       
        private void UpdateCategorySearchCount(string category)
        {
            if (searchCounts.ContainsKey(category))
            {
                searchCounts[category]++;
            }
            else
            {
                searchCounts[category] = 1;
            }
        }
        private void UpdateDateSearchCount(DateTime date)
        {
            if (searchCounts.ContainsKey(date.ToString()))
            {
                searchCounts[date.ToString()]++;
            }
            else
            {
                searchCounts[date.ToString()] = 1;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear previous results
                dgvEventsAndAnnouncements.DataSource = null;


                DateTime startDate = dpEAStartDate.Value;
                DateTime endDate = dpEAEndDate.Value;

                var filteredDateEvents = events.SelectMany(ea => ea.Value).Where(ed => ed.Date < startDate && ed.Date > endDate);

                dgvEventsAndAnnouncements.DataSource = filteredDateEvents.ToList();

                foreach (var ev in filteredDateEvents)
                {
                    UpdateDateSearchCount(ev.Date);
                }

                if (cbEACategory.SelectedItem != null)
                {
                    string category = cbEACategory.SelectedItem.ToString();

                    if (!string.IsNullOrEmpty(category))
                    {
                        var filteredCategoryEvents = events.SelectMany(ea => ea.Value)
                            .Where(ev => ev.Category.Contains(category))
                            .ToList();

                        dgvEventsAndAnnouncements.DataSource = filteredCategoryEvents.ToList();

                        // Update search counts
                        foreach (var ev in filteredCategoryEvents)
                        {
                            UpdateCategorySearchCount(ev.Category);
                        }
                    }

                    if (cbEACategory.SelectedItem.Equals("All Events & Announcements"))
                    {
                        DisplayEvents();
                    }

                    // Recommend events
                    RecommendEvents();
                    }
                }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RecommendEvents()
        {
            var topSearches = searchCounts.OrderByDescending(x => x.Value).Take(3);

            if (topSearches.Any())
            {
                rtbRecommendations.Text = "Recommended Events based on your searches:";
                foreach (var search in topSearches)
                {
                    var recommendedEvents = events.SelectMany(ea => ea.Value)
                        .Where(ev => ev.Category == search.Key)
                        .Take(2);  // Show top 2 recommendations for each category

                    if (recommendedEvents.Any())
                    {
                        rtbRecommendations.Text = $"\n  - Category: {search.Key}";
           
                        foreach (var ev in recommendedEvents)
                        {
                            rtbRecommendations.Text += $"\n    * {ev.Name} ({ev.Date})"; // Include event date
                        }
                    }
                    // Sort the recommended events by date
                    SortEventsByDate(recommendedEvents.ToList());
                }
            }
        }
        private void SortEventsByDate(List<EventsAndAnnouncements> events)
        {
            QuickSort(events, 0, events.Count - 1);
        }

        private void QuickSort(List<EventsAndAnnouncements> events, int left, int right)
        {
            if (left < right)
            {
                int pivotIndex = Partition(events, left, right);
                QuickSort(events, left, pivotIndex - 1);
                QuickSort(events, pivotIndex + 1, right);
            }
        }

        private int Partition(List<EventsAndAnnouncements> events, int left, int right)
        {
            // Choose a pivot element (e.g., the last element)
            EventsAndAnnouncements pivot = events[right];

            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                if (events[j].Date <= pivot.Date)
                {
                    i++;
                    Swap(events, i, j);
                }
            }

            Swap(events, i + 1, right);
            return i + 1;
        }

        private void Swap(List<EventsAndAnnouncements> events, int i, int j)
        {
            EventsAndAnnouncements temp = events[i];
            events[i] = events[j];
            events[j] = temp;
        }

        //Ensures the application actually closes when the big red X is pressed.
        private void eventsAndAnnouncementsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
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

            this.Hide();
            mm.Show();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cbEACategory.SelectedItem = null;
            dpEAStartDate.Value = DateTime.Now;
            dpEAEndDate.Value = DateTime.Now;

            DisplayEvents();
        }
    }
}
