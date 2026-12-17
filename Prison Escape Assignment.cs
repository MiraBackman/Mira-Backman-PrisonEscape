
// Assignment 2: Prison Escape

//Background story
Console.WriteLine(@"You feel the faint splatter of water dripping onto your face.
Where am I? It's cold and dark and you have no recollection of what happened.
Slowly, you begin opening your eyes..
As conciousness slowly returns, you realize that you are in prison.
You see the outline of a mirror on the other side of the room, do you walk up to it?");
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("|Remember, every action has consequences.|");
Console.ResetColor();

bool hasKey = false;
bool hasScrewdriver = false;
bool hasUniform = false;
string answer = Console.ReadLine();

// Scenario 1 with items

while (answer != "yes" && answer != "no")
{
   answer = Console.ReadLine();
}
if (answer == "yes")
{
    Console.WriteLine(@"You begin to walk towards the mirror. You look rough, what happened exactly?
You notice that your clothes are gone, and you begin to come to the realization that you have to escape.");
}
else if (answer == "no")
{
    Console.WriteLine(@"You decide to stay put, but help is not coming.
Your conciousness fades once more.. Are you sure?");

    answer = Console.ReadLine();

    while (answer != "yes" && answer != "no")
    {
        answer = Console.ReadLine();
    }
    if (answer == "no")
    {
        Console.WriteLine("You stand up and decide to look around. To help you get out of this place, and maybe find out what happened..");
    }
    else if (answer == "yes")
    {
        Console.WriteLine(@"GAME OVER.
Please try again."); 
    }
    return;
}


// Scenario 2
Console.WriteLine(@"You look around, you notice a couple boxes.
Do you look inside?");

answer = Console.ReadLine();

while (answer != "yes" && answer != "no")
{
    answer = Console.ReadLine();
}
if (answer == "yes")
{
    hasKey = true;
    Console.WriteLine(@"You found a key! I wonder where it leads..");
}
else if (answer == "no")
{
    Console.WriteLine("You stand put. It gets you nowhere, are you certain?");

    answer = Console.ReadLine();

    while (answer != "yes" && answer != "no")
    {
        answer = Console.ReadLine();
    }
    if (answer == "no")
    {
        hasKey = true;
        Console.WriteLine("You decide to look after all, you manage to find a key!");
    }
    else if (answer == "yes")
    {
        hasKey = false;
        Console.WriteLine("You get nowhere and you decide to give up.");
    }
}

if (hasKey == true)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Added to your inventory : 🔑");
    Console.ResetColor();
}

// Scenario 3
Console.WriteLine(@"Maybe It's best if I look around some more..
I spin around and notice something shining by the small window. Do I dare look?");
answer = Console.ReadLine();

while (answer != "yes" && answer != "no")
    {
        answer = Console.ReadLine();
    }
    if (answer == "yes")
    {
         hasScrewdriver = true;
        Console.WriteLine("You walk closer and realize It's a screwdriver!");
    }
    else if (answer == "no")
    {
        Console.WriteLine(@"You look around to see what you could do with the key, to no avail. Do you wish to try again?");
       
        answer = Console.ReadLine();
        while (answer != "yes" && answer != "no")
    {
        answer = Console.ReadLine();
    }

    if (answer == "yes")
    {
        hasScrewdriver = true;
        Console.WriteLine("You walk closer and realize It's a screwdriver!");
    }
    else if (answer == "no")
    {
        hasScrewdriver = false;
        Console.WriteLine(@"You give up. Shame..");
    }
    }
if (hasScrewdriver == true)
{
     Console.ForegroundColor = ConsoleColor.Red;
     Console.WriteLine("Added to your inventory : 🪛");
     Console.ResetColor();
}
//Scenario 4
    Console.WriteLine(@"I suppose i could start digging.. Although I'm so cold. I need to find something warm..
Suddenly I see something just outside of the bars, if only i could reach it..
Maybe It's worth trying?");

answer = Console.ReadLine();

while (answer != "yes" && answer != "no")
    {
        answer = Console.ReadLine();
    }

    if (answer == "yes")
    {
         hasUniform = true;
        Console.WriteLine(@"You reach out your arm between the bars, your fingers just grasping the object.
You stretch out even more and get a hold of something soft. Is that a uniform?!");
    }
    else if (answer == "no")
    {
        Console.WriteLine(@"It's risky, the guards could see you. Although you are very cold..
Do you dare try?");
       
        answer = Console.ReadLine();
        while (answer != "yes" && answer != "no")
    {
        answer = Console.ReadLine();
    }
    if (answer == "yes")
    {
        hasUniform = true;
        Console.WriteLine(@"You reach out your arm between the bars, your fingers just grasping the object.
You stretch out even more and get a hold of something soft. Is that a uniform?!");    
    }
    else if (answer == "no")
    {
        hasUniform=false;
        Console.WriteLine(@"It's too risky, you cannot have anyone knowing you're planning your escape.");
    }
    }
if (hasUniform == true)
{
     Console.ForegroundColor = ConsoleColor.Green;
     Console.WriteLine("Added to your inventory : 👕");
     Console.ResetColor();
}

//Inventory check
Console.WriteLine("Phew.. You decide to check what exactly you have now, now It's time for a plan.");
answer = Console.ReadLine();

while (answer != "yes")
    {
        answer = Console.ReadLine();
    }
    if (answer == "yes")
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(@"----INVENTORY----");
        Console.ResetColor();

        if(hasKey)
        {
        Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("     | 🔑  |"); 
        Console.ResetColor();
        }
        if(hasScrewdriver)
        {
         Console.ForegroundColor = ConsoleColor.Red;
             Console.WriteLine("     | 🪛   |");
         Console.ResetColor();
        }
        if(hasUniform)
        {
         Console.ForegroundColor = ConsoleColor.Green;
             Console.WriteLine("     | 👕  |");
         Console.ResetColor();
        }
    }
   
//The 4 different escape routes
Console.WriteLine(@"You look around, you finally have a way out. 
Which way is the best way?
1, You spot a cell door along the corridor, I wonder if I can open it?
2, You spot a latch in the wall next to the toilets, I wonder if i can open it?
3, You spot a service hatch, maybe i could open it?
4, You also spot a laudry exit, perhaps you could sneak out");
 Console.ForegroundColor = ConsoleColor.Red;
 Console.WriteLine("Which is the best way? 1, 2, 3 or 4?");
 Console.ResetColor();

    int escapeRoute = Convert.ToInt32(Console.ReadLine());
    switch(escapeRoute)
{
    case 1: //Cell door
    if(hasKey && hasUniform)
    {
        Console.WriteLine("You manage to open the cell door and walk out pretending to be a guard.");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("You made it!");
            Console.ResetColor();
    }
    else if (hasKey && !hasUniform)
    {
        Console.WriteLine("You manage to escape but the guards catch you!!");
    }
    else
    {
         Console.WriteLine("You can't open the cell door.");
    }
    break;

    case 2: //latch
    if(hasScrewdriver)
    {
        Console.WriteLine(@"You manage to open the latch and crawl trough the tunnel system without anyone seeing you.");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("You made it!");
            Console.ResetColor();
    }
    else if (!hasScrewdriver)
    {
        Console.WriteLine("You can't open the latch.");
    }
    break;

        case 3: //service hatch
    if(hasKey && hasScrewdriver)
    {
        Console.WriteLine(@"You manage to crack open the service hatch with your key and screwdriver.
You crawl through and enter an abandoned room within the prison.
From here on out you sneak out through different hallways.");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("You made it!");
            Console.ResetColor();
    }
    else if (hasKey && !hasScrewdriver)
    {
        Console.WriteLine("You almost had it, you managed to almost open the hatch but you still need something else..");
    }
    else
    {
         Console.WriteLine("You almost had it, you managed to almost open the hatch but you still need something else..");
    }
    break;

    case 4: // Laundry exit

    if (hasUniform)
    {
        Console.WriteLine(@"You put on your uniform and manage to sneak out, but you hear voices in the distance..
Do you decide to make a run for it? yes or no?");

        answer = Console.ReadLine();

        if (answer == "yes")
        {
            Console.WriteLine(@"You start running, you pray that no one hears you nor sees you.
Your heart hammers through your ribs, the sweat beading down your forehead.");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Dun..Dun..Dun");
            Console.ResetColor();

            Console.WriteLine(@"You shriek, you hear someone coming towards you.. 
You look back and your eyes fill with panic as you see a guard.
They catch you..");
        }
        else if (answer == "no")
        {
            Console.WriteLine(@"You decide to continue walking and keeping to the walls, blending into the shadows.
Tip..toe.. After some time you stop hearing voices, you can finally breathe out.");

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("You made it!");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }
    }
    else
    {
        Console.WriteLine(@"You reach the laundry exit and manage to sneak out.
But you are not disguised. A guard notices you and begins to rush towards you.
Uh oh. You have been caught.");
    }
    break;

    default:
    Console.WriteLine("Invalid!");
    break;
}

    
    

    