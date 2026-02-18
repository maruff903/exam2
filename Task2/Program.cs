using Task2;

Task2.Post post1 = new Task2.Post()
{
    Title = "Life",
    Description = "Life is beautiful",
    LikeCount = 32,
    Comments = { "Good","Tajikiston ba besh"}
};

post1.Publish();
post1.Like();

Post post2 = new Post()
{
    Title = "Movies",
    Description = "Best movies",
    LikeCount = 32,
    Comments = { "Good","Not good"}
};
post2.Publish();
post2.Like();

Post post3 = new Post()
{
    Title = "Manager",
    Description = " good manager",
    LikeCount = 3,
    Comments = { "Good", "Amazing"}
};

post3.Publish();
post3.Like();

Post post4 = new Post()
{
    Title = "Books",
    Description = " Best books ",
    LikeCount = 323,
    Comments = { "Good", "Best"}
};

post4.Publish();
post4.Like();

Post post5 = new Post()
{
    Title = "History",
    Description = "good history",
    LikeCount = 45,
    Comments = { "Good", "Wooow"}
};

post5.Publish();
post5.Like();

post1.GetPost();
System.Console.WriteLine();
post2.GetPost();
System.Console.WriteLine();
post3.GetPost();
System.Console.WriteLine();
post4.GetPost();
System.Console.WriteLine();
post5.GetPost();
System.Console.WriteLine();