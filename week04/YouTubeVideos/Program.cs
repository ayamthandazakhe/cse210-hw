namespace YouTubeVideo;

class Program
{
    static void Main(string[] args)
    {
        // Create four video objects.
        Video video1 = new Video(
            "Exploring the Beauty of South Africa",
            "Thando Travels",
            420);

        Video video2 = new Video(
            "How to Make Perfect Homemade Pizza",
            "Chef Lwazi",
            615);

        Video video3 = new Video(
            "Beginner C# Programming Tutorial",
            "Code with Sam",
            900);

        Video video4 = new Video(
            "A Day in the Life of a University Student",
            "Student Diaries",
            540);

        // Add comments to the first video.
        video1.AddComment(new Comment("Lebo", "South Africa is beautiful!"));
        video1.AddComment(new Comment("Sipho", "I would love to visit these places."));
        video1.AddComment(new Comment("Amahle", "The scenery is amazing."));
        video1.AddComment(new Comment("Kabelo", "Please make another travel video."));

        // Add comments to the second video.
        video2.AddComment(new Comment("Zanele", "This recipe looks delicious."));
        video2.AddComment(new Comment("Musa", "I tried it and my family loved it."));
        video2.AddComment(new Comment("Nandi", "Can I use wholewheat flour?"));
        video2.AddComment(new Comment("Jason", "Easy to follow instructions!"));

        // Add comments to the third video.
        video3.AddComment(new Comment("Peter", "This helped me understand classes."));
        video3.AddComment(new Comment("Ayanda", "Please upload more C# lessons."));
        video3.AddComment(new Comment("Neo", "Great explanation for beginners."));
        video3.AddComment(new Comment("Liam", "The examples made everything clearer."));

        // Add comments to the fourth video.
        video4.AddComment(new Comment("Keisha", "University life is challenging but fun."));
        video4.AddComment(new Comment("Bongani", "I can relate to this so much."));
        video4.AddComment(new Comment("Sarah", "Good luck with your studies!"));
        video4.AddComment(new Comment("Mvelo", "Keep sharing your student experience."));

        // Store all videos in a list.
        List<Video> videos = new List<Video>
        {
            video1,
            video2,
            video3,
            video4
        };

        // Display the information for every video.
        Console.WriteLine("              YOUTUBE VIDEO PROGRAM");
        Console.WriteLine("       Videos, Authors, and Viewer Comments");
        Console.WriteLine();

        foreach (Video video in videos)
        {
            video.DisplayVideoInformation();
        }

        Console.WriteLine("Thank you for viewing the videos!");
    }
}
