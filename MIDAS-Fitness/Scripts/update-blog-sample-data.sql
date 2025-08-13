-- Update existing sample posts to use MiDAS Fitness branding
UPDATE BlogPosts 
SET Title = 'A Complete Gym Experience',
    Subtitle = 'Achieve Your Fitness Goals with MiDAS Fitness',
    Content = REPLACE(Content, 'Fly Fitness', 'MiDAS Fitness')
WHERE Id = 1;

UPDATE BlogPosts 
SET Title = 'Benefits of Group Fitness Classes at MiDAS Fitness Gym',
    Subtitle = 'The Ultimate Guide',
    Content = REPLACE(Content, 'Fly Fitness', 'MiDAS Fitness')
WHERE Id = 2;

UPDATE BlogPosts 
SET Content = REPLACE(Content, 'Fly Fitness', 'MiDAS Fitness')
WHERE Id = 3;