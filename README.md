\# ❄️ Console SnowWar Game



My very first C# project! A turn-based artillery strategy game played in the console command line. Two teams (Red vs. Blue) try to hit each other by calculating the correct angle and velocity, considering dynamic wind conditions.



\## 🎮 Features

\* \*\*Physics Engine:\*\* Custom implementation of projectile motion equations ($x = v\_0 \\cos(\\theta)t$, $y = v\_0 \\sin(\\theta)t - \\frac{1}{2}gt^2$).

\* \*\*Dynamic Wind:\*\* Random wind generation affects the projectile's trajectory each turn.

\* \*\*Procedural Terrain:\*\* Walls and player positions are randomized every game.

\* \*\*Console Graphics:\*\* Custom ASCII rendering using coordinate manipulation.



\## 🕹️ How to Play

1\.  Run the game.

2\.  Enter \*\*Velocity\*\* (Speed) between 5-25.

3\.  Enter \*\*Angle\*\* between -85 and 85.

4\.  Watch the throw! Try to hit the opponent team's players.



\## 👨‍💻 Tech Stack

\* C# (.NET Console Application)

\* System.Threading (for animations)

