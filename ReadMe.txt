                                         /***********************************************
                                           Municipal Services Windows Forms Application
                                          ***********************************************/


Minimum System Requirements:
****************************

Operating System - Windows 8.1, 10 or 11.
---------------------------------------------------------------------------------------------------------------------------------------

Minimum Hardware requirements:
******************************

CPU/PROCESSOR --> 1.8 GHz or faster processor. Quad-core or better recommended.

RAM --> 2 GB of RAM; 8 GB of RAM recommended (2.5 GB minimum if running on a virtual machine).

HARD DISK DRIVE(HDD) STORAGE --> Minimum of 800MB up to 210 GB of available hard disk space, depending on features installed; typical installations require 20-50 GB of free space of hard disk space.

SOLID STATE DRIVE(SSD) STORAGE --> To improve performance, install Windows and Visual Studio on a solid state drive.

RESOLUTION --> Video card that supports a minimum display resolution of 720p (1280 by 720); Visual Studio will work best at a resolution of WXGA (1366 by 768) or higher.
---------------------------------------------------------------------------------------------------------------------------------------
Software Requirements:
**********************

DEVELOPMENT ENVIRONMENT --> Visual Studio 2017 or later.

.NET FRAMEWORK --> Version 4.7 or higher.

DATABASE ENVIRONMENT --> SQL Server Management Studio 19 (SSMS).
---------------------------------------------------------------------------------------------------------------------------------------

How To Run The Application:
***************************

1. Download the application that will be a zipped folder from GitHub or VCLearn.

2. Open the folder and look for the file named MuncipalServicesApp_PROG7312_ST10088764.exe 
(This will be located at the following location in the folder: MuncipalServicesApp_PROG7312_ST10088764/bin/Debug).

5. Double click on the file to run the application.

6. Check to see if the program runs correctly. 

7. I have included a video in the zip and on YouTube to view, 
   here is the link: https://youtu.be/yNVQ579M-jw
---------------------------------------------------------------------------------------------------------------------------------------

System Functionalities:
***********************
1. The user is able to report any issues they are experiencing.
2. Once the information has been successfully entered, the application will display the information so that the user can see that their details have been saved.
---------------------------------------------------------------------------------------------------------------------------------------
---------------------------------------------------------------------------------------------------------------------------------------

                                                                     PART 2 
                                                                    ********

Changes and Corrections:
************************
1. The container within the Issues class has been removed.
2. A folder is now created in the users downloads to ensure the attachments can be found.
3. Adding to this, the location of where the attachments are saved is also displayed to the user to find them.
4. Logos and icons have been included for each frame.
5. The application will now close completely when clicking the big red X.
6. Every time a new form is opened, the old one is now hidden using .Hide(). This is because I have upgraded the .NET version to the latest one and the app will not run if I use .Close() for some reason. I will attempt to fix it for the final part.
---------------------------------------------------------------------------------------------------------------------------------------

Minimum System Requirements:
****************************

Operating System - Windows 8.1, 10 or 11.
---------------------------------------------------------------------------------------------------------------------------------------

Minimum Hardware requirements:
******************************

CPU/PROCESSOR --> 1.8 GHz or faster processor. Quad-core or better recommended.

RAM --> 2 GB of RAM; 8 GB of RAM recommended (2.5 GB minimum if running on a virtual machine).

HARD DISK DRIVE(HDD) STORAGE --> Minimum of 800MB up to 210 GB of available hard disk space, depending on features installed; typical installations require 20-50 GB of free space of hard disk space.

SOLID STATE DRIVE(SSD) STORAGE --> To improve performance, install Windows and Visual Studio on a solid state drive.

RESOLUTION --> Video card that supports a minimum display resolution of 720p (1280 by 720); Visual Studio will work best at a resolution of WXGA (1366 by 768) or higher.
---------------------------------------------------------------------------------------------------------------------------------------

Software Requirements:
**********************

DEVELOPMENT ENVIRONMENT --> Visual Studio 2017 or later.

.NET FRAMEWORK --> Version 4.7 or higher.

DATABASE ENVIRONMENT --> SQL Server Management Studio 19 (SSMS).
---------------------------------------------------------------------------------------------------------------------------------------

Installation and Setup:
***********************

1. Download the Project
   ~ Download the project files from the provided source (e.g., GitHub) or receive them directly.
   ~ Extract the ZIP file to a location of your choice if the project files are compressed.

2. Open the Project in Visual Studio
   ~ Launch Visual Studio.
   ~ Go to File > Open > Project/Solution.
   ~ Navigate to the folder containing the extracted project files and select the "MuncipalServicesApp_ST10088764_PROG7312.sln" file.

3. There is a database that can be accessed to permanently store all of the information on Azure. 

4.1 I have included a backup file, which should allow you to simply place that in this directory: C:\Program Files\Microsoft SQL Server\MSSQL15.SQLEXPRESS\MSSQL\Backup. This should allow all of the data to remain and no longer require you to recreate the database.

4.2 In the event that 4.1 does not work, I have attached the query file that was designed on SSMS (SQL Server Management Studio) to run this on any other device.
	4.2.1 Incase that does not show, I have also placed the queries here.
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

create database UsersForMuncipalApp_PROG7312_POE;

use UsersForMuncipalApp_PROG7312_POE;

create table Users (
UserID int NOT NULL IDENTITY(1,1) PRIMARY KEY,
FirstName varchar(255) NOT NULL,
LastName varchar(255) NOT NULL,
Residence varchar(255) NOT NULL,
Email varchar(255) NOT NULL,
Password varchar(255) NOT NULL
);

select * from Users;

4.3 Open the query file/ copy the query from here, paste it in SSMS and select Execute.
4.4 Be sure to copy the server name of your SSMS to the connection string located in the class called Connections.cs and registerForm.cs in the Program under Solution Explorer. 
	4.4.1 Ensure that your server name on SSMS replaces this part: KELLYS-LAPTOP\SQLEXPRESS from the connection string, leaving everything else the same.
(I know this is not a very efficient way to do it. I normally use Azure, however they have restricted access to us so we are no longer able to create databases on Azure.)
5. I have included a video in the zip and on YouTube to view, here is the link: https://youtu.be/yNVQ579M-jw
---------------------------------------------------------------------------------------------------------------------------------------

How to Compile the Application:
*******************************

1. Build the Project:
   ~ In Visual Studio, navigate to Build > Build Solution or press "Ctrl + Shift + B".
   ~ Ensure that the build completes successfully with no errors.

2. Run the Application:
   ~ After building, start the application by selecting Debug > Start Debugging or by pressing "F5".
---------------------------------------------------------------------------------------------------------------------------------------

Running and Using MuncipalServicesApp_ST10088764_PROG7312:
**********************************************************

1. Starting the Application:
   ~ You will be taken to the registration: 
	- Enter your details to register an account.
   ~ You can then log in with those details. 
	- You can also log in with the following details: 
		Email: ==> admin@gmail.com
		Password: ==> password
   ~ The Main Menu will appear, offering three options:
	- Report Issues (enabled and ready for use)
	- Local Events and Announcements (enabled and ready for use)
	- Service Request Status (to be implemented later)

2. Reporting Issues:
   ~ Click the Report Issues button to navigate to the reporting form.
   ~ Fill out the form with the following information:
	- Location: Enter the location where the issue is observed.
	- Category: Select the category of the issue from the dropdown list (e.g., Sanitation, Road).
	- Description: Provide a detailed description of the issue.
	- Attachment: Attach a relevant file or image by clicking the Attach File button.
   ~ A progress bar will reflect the completion status, incrementing as each section is completed.
   ~ Once all sections are completed, click the Submit button to report the issue.
   ~ A confirmation message will indicate successful submission.

3. Viewing all Events and Announcements:
   ~ Click the Events and Announcements button to navigate to the events and announcements form.
   ~ From here you will be able to see all of the current events and announcements that have been hardcode (I'm sorry I wanted to change it but ran out of time).
   ~ Clicking on the combo box by selecting a category will allow the user to filter or search for events by category. 
   ~ They can do the same with the dates by selecting a start date and an end date.
   ~ Clicking search will display the result of their chosen category or date.
   ~ Clicking reset will display all of the events and announcements again, click this button before you attempt to use one of the dates or category, they will not work together.

4. Navigating Back to Main Menu:
   ~ To return to the main menu, use the Main Menu button.

5. Exiting the Application:
   ~ To exit, click the Exit or the big red X.
---------------------------------------------------------------------------------------------------------------------------------------

Additional Details:
*******************

How to Use Specific Features:

   ~ Progress Bar:
	- As you fill in each section of the "Report Issues" form, the progress bar will update. It shows how much of the form is 	completed, helping guide you through the process.

   ~ Attachment Handling:
	- When attaching files, they are saved in the "Uploads" folder within your downloads folder. Ensure that the files are    	in an accessible location when selecting them.
---------------------------------------------------------------------------------------------------------------------------------------

Notes for First-Time Users:
***************************

   ~ Ensure that you have the required .NET Framework installed on your system before running the application.
   ~ Follow the prompts within the application to report issues accurately.
   ~ The application is designed to be intuitive, with visual cues like the progress bar to guide you through the reporting process.
---------------------------------------------------------------------------------------------------------------------------------------
---------------------------------------------------------------------------------------------------------------------------------------

                                                                     PART 3 - FINAL 
                                                                    ****************

Changes and Corrections:
************************
1. Recommendations on the Events and Announcements Form are now randomized to ensure that even if the most-frequently searched category is the determining factor, by randomizing the previously-searched categories, each time a user clicks the search button, a different recommendation would be made, but still based on their previous queries. 

2. Login was removed due to it not being necessary.
---------------------------------------------------------------------------------------------------------------------------------------

Minimum System Requirements:
****************************

Operating System - Windows 8.1, 10 or 11.
---------------------------------------------------------------------------------------------------------------------------------------

Minimum Hardware requirements:
******************************

CPU/PROCESSOR --> 1.8 GHz or faster processor. Quad-core or better recommended.

RAM --> 2 GB of RAM; 8 GB of RAM recommended (2.5 GB minimum if running on a virtual machine).

HARD DISK DRIVE(HDD) STORAGE --> Minimum of 800MB up to 210 GB of available hard disk space, depending on features installed; typical installations require 20-50 GB of free space of hard disk space.

SOLID STATE DRIVE(SSD) STORAGE --> To improve performance, install Windows and Visual Studio on a solid state drive.

RESOLUTION --> Video card that supports a minimum display resolution of 720p (1280 by 720); Visual Studio will work best at a resolution of WXGA (1366 by 768) or higher.
---------------------------------------------------------------------------------------------------------------------------------------

Software Requirements:
**********************

DEVELOPMENT ENVIRONMENT --> Visual Studio 2017 or later.

.NET FRAMEWORK --> Version 4.7 or higher.

DATABASE ENVIRONMENT --> SQL Server Management Studio 19 (SSMS).
---------------------------------------------------------------------------------------------------------------------------------------

Installation and Setup:
***********************

1. Download the Project
   ~ Download the project files from the provided source (e.g., GitHub) or receive them directly.
   ~ Extract the ZIP file to a location of your choice if the project files are compressed.

2. Open the Project in Visual Studio
   ~ Launch Visual Studio.
   ~ Go to File > Open > Project/Solution.
   ~ Navigate to the folder containing the extracted project files and select the "MuncipalServicesApp_ST10088764_PROG7312.sln" file.

3. There is a json file that can be accessed to permanently store all of the information. 

4. I have included a video in the zip and on YouTube to view, here is the link: https://youtu.be/yNVQ579M-jw
---------------------------------------------------------------------------------------------------------------------------------------

How to Compile the Application:
*******************************

1. Build the Project:
   ~ In Visual Studio, navigate to Build > Build Solution or press "Ctrl + Shift + B".
   ~ Ensure that the build completes successfully with no errors.

2. Run the Application:
   ~ After building, start the application by selecting Debug > Start Debugging or by pressing "F5".
---------------------------------------------------------------------------------------------------------------------------------------

Running and Using MuncipalServicesApp_ST10088764_PROG7312:
**********************************************************

1. Starting the Application:
   ~ The Main Menu will appear, offering three options:
	- Report Issues (enabled and ready for use)
	- Local Events and Announcements (enabled and ready for use)
	- Service Request Status (enabled and ready for use)

2. Reporting Issues:
   ~ Click the Report Issues button to navigate to the reporting form.
   ~ Fill out the form with the following information:
	- Location: Enter the location where the issue is observed.
	- Category: Select the category of the issue from the dropdown list (e.g., Sanitation, Road).
	- Description: Provide a detailed description of the issue.
	- Attachment: Attach a relevant file or image by clicking the Attach File button.
   ~ A progress bar will reflect the completion status, incrementing as each section is completed.
   ~ Once all sections are completed, click the Submit button to report the issue.
   ~ A confirmation message will indicate successful submission.

2. Reporting Issues:
   ~ Click the Report Issues button to navigate to the reporting form.
   ~ Fill out the form with the following information:
	- Location: Enter the location where the issue is observed.
	- Category: Select the category of the issue from the dropdown list (e.g., Sanitation, Road).
	- Description: Provide a detailed description of the issue.
	- Attachment: Attach a relevant file or image by clicking the Attach File button.
   ~ A progress bar will reflect the completion status, incrementing as each section is completed.
   ~ Once all sections are completed, click the Submit button to report the issue.
   ~ A confirmation message will indicate successful submission.

3. Viewing all Events and Announcements:
   ~ Click the Events and Announcements button to navigate to the events and announcements form.
   ~ From here you will be able to see all of the current events and announcements that have been hardcode (I'm sorry I wanted to change it but ran out of time).
   ~ Clicking on the combo box by selecting a category will allow the user to filter or search for events by category. 
   ~ They can do the same with the dates by selecting a start date and an end date.
   ~ Clicking search will display the result of their chosen category or date.
   ~ Clicking reset will display all of the events and announcements again, click this button before you attempt to use one of the dates or category, they will not work together.

4. Viewing Service Request Status':
	~ Click the Service Request Status button to navigate to the service request status form.
	~ From here you will be able to view the status of each issue, since a service would be requested based on the issue at hand.
	~ A graph will display next to the service requests status' to give a visual representation of what is happening.

5. Navigating Back to Main Menu:
   ~ To return to the main menu, use the Main Menu button.

6. Exiting the Application:
   ~ To exit, click the Exit or the big red X.
---------------------------------------------------------------------------------------------------------------------------------------

Additional Details:
*******************

How to Use Specific Features:

   ~ Progress Bar:
	- As you fill in each section of the "Report Issues" form, the progress bar will update. It shows how much of the form is 	completed, helping guide you through the process.

   ~ Attachment Handling:
	- When attaching files, they are saved in the "Uploads" folder within your downloads folder. Ensuring that the files are    	in an accessible location when selecting them.
---------------------------------------------------------------------------------------------------------------------------------------

Notes for First-Time Users:
***************************

   ~ Ensure that you have the required .NET Framework installed on your system before running the application.
   ~ Follow the prompts within the application to report issues accurately.
   ~ The application is designed to be intuitive, with visual cues like the progress bar to guide you through the reporting process.
---------------------------------------------------------------------------------------------------------------------------------------
Data Structures and Their Contributions:
****************************************
1. Binary Search Tree (BST)
   	~ Role: The BST organizes and stores service requests by Request ID in a sorted manner, making it efficient to search for and    	retrieve specific requests by ID.
   	~ Efficiency: In a balanced BST, search, insert, and delete operations are O(log n), making it efficient for frequent additions 	and lookups of service requests.
   	~ Example: When a new service request is added, it is placed in the BST by Request ID. This allows efficient retrieval of 	service request details when the user searches for a specific ID.

2. AVL Tree (Self-Balancing BST)
	~ Role: To prevent the BST from becoming unbalanced, an AVL Tree is used. AVL Trees automatically balance after each insertion 	and deletion.
	~ Efficiency: An AVL Tree ensures that the maximum height of the tree remains O(log n), ensuring that search and retrieval 	times stay efficient even after many insertions.
	~ Example: When there are multiple service requests, such as IDs 1, 2, and 3, the AVL Tree adjusts itself to maintain balance, 	ensuring that any further lookups for Request ID are quick and efficient.

3. Priority Queue (for High-Priority Requests)
	~ Role: The priority queue manages service requests based on priority (e.g., emergency repairs take precedence).
	~ Efficiency: The highest priority request can be retrieved in O(1) time, with insertion in O(log n), making it optimal for 	managing urgent requests.
	~ Example: Suppose a high-priority request is added for an urgent waterline fix. The priority queue places this request at the 	front, allowing it to be addressed before other lower-priority requests.

4. Graph (Dependency Management)
	~ Role: The graph represents dependencies between service requests. Each node represents a request, and edges represent 	dependencies.
	~ Efficiency: The graph provides an organized way to model complex dependencies, allowing traversal algorithms like BFS or DFS 	to find all dependent tasks of a request in O(V + E) time.
	~ Example: If a waterline repair depends on a road repair being completed first, an edge is created between the two requests. 	The program can traverse the graph to display all dependencies, helping users see which tasks must be completed first.

5. Minimum Spanning Tree (MST) - For Efficient Display of Dependencies
	~ Role: The MST helps to identify a minimal subset of dependencies that connects all service requests, reducing the visual 	complexity when displaying relationships.
	~ Efficiency: The MST minimizes the edges in the graph, making it efficient to display dependencies without clutter, especially 	in scenarios where there are many interconnected requests.
	~ Example: Using Prim's or Kruskal's algorithm, the MST finds the minimal connections among service requests to help users 	focus on essential dependencies without overwhelming the display with redundant connections.

Example Workflow:
*****************
1.Report an Issue: User submits a service request.
2.Service Request Status: All requests are displayed in a sorted list using the AVL Tree, which maintains balanced and efficient searching.
3.View Dependencies: The user selects a request, and the application displays dependencies using the Graph data structure, optimized with an MST to simplify the display.
---------------------------------------------------------------------------------------------------------------------------------------
