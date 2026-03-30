# StrangerThings
a Text Based RPG Games created from Stranger Things Series

PROJECT TITLE
ECHOES OF THE UPSIDE REALM

GROUP MEMBERS

1. WAN DAMIA RAIHANAH BINTI WAN ROSMADI - 24005366
2. QASRINA ANEESA BINTI ABDUL SUKUR - 24005630
3. ⁠MEGAT MUHAMAD SYAFIQ BIN MEGAT MUHAIMIN HASRIN - 24005557
4. HAZEEM DANIEL BIN OZAIDI - 24001124
5. ⁠MUHAMMAD HAIREL HAQIMY BIN ABDULLAH - 24005397
6. MUHAMMAD FARIS BIN ALFIAN - 24005661
7. EDNA MARYAM BINTI HASANUDDIN - 24006208

PROJECT DESCRIPTION
Echoes Of The Upside Realm is a console-based role-playing game developed using C#. The game allows players to choose a character, select a difficulty level, and progress through multiple levels while battling enemies. The player must manage both health and sanity to survive and complete the game. The system is designed using object-oriented programming principles to ensure modularity and scalability.

SYSTEM FEATURES

* Main menu navigation system
* Difficulty selection (Easy, Normal, Hard, Nightmare)
* Character selection (Eleven, Will, Mike)
* Turn-based battle system
* Special abilities for each character
* Inventory and item usage system
* Level progression system
* Experience and leveling system

OOP CONCEPTS USED

* Encapsulation: Player attributes such as health and sanity are controlled using properties
* Inheritance: Eleven, Will, and Mike inherit from the Player class
* Polymorphism: Methods like Attack() and SpecialAbility() are overridden in subclasses
* Abstraction: Game logic is separated into classes such as GameController, Level, and MenuSystem

HOW TO RUN THE PROGRAM

Option 1: Using Visual Studio

1. Open the solution in Visual Studio
2. Build the project
3. Run the program using Start Debugging (F5)

Option 2: Using Terminal (dotnet CLI)

1. Open Command Prompt / Terminal
2. Navigate to the project folder
   Example:
   cd StrangerThings
3. Build the project (optional but recommended):
   dotnet build
4. Run the program:
   dotnet run

The game will start in the terminal, and you can interact with it by entering choices using the keyboard.


PROJECT STRUCTURE

File                  Description
Program.cs            Entry point of the application
GameController.cs     Controls game logic and battle system
MenuSystem.cs         Handles menu navigation and user input
Player.cs             Defines Player class and character subclasses
Enemy.cs              Defines enemy behavior and attributes
Level.cs              Manages level progression
Difficulty.cs         Handles difficulty scaling and calculations
Inventory.cs          Manages player inventory
Item.cs               Defines items and their effects

