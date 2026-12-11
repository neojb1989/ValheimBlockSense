# BlockSenseMod
This mods makes it so that the exclamation mark on enemies is also used to indicate whether or not you can block or parry an incoming attack.
One exclamation marks represents an attack that can be safely blocked.
Two represents an attack that can be safely parried, but not blocked.
Three represents an attack you should dodge.

Additionally, the exclamation marks are colored according to that same theme.
1 Green mark means safe to block
1 Green and 1 Yellow means you are on the edge of not being able to block, and the random nature of the game's damage may make the block fail, so a parry is recommended.
2 Yellow means you can only Parry the attack.
2 Yellow 1 Orange means you are on the edge of not being able to Parry, and again given the random nature of the game's damage + the max health decay every second means you may want to dodge.
3 Orange means you should dodge.

The color of the enemy's remaining health bar will also align with this idea.
This does also work on bosses, but as they do not have the exclamation mark on them, it just changes their boss health bar color.


## Installation (manual)
Requirements
BepInEx 5.x
Jötunn

Copy the BlockSense.dll into the BepInEx/plugins folder.
Once you run the game, the .cfg config file (where you can choose your colors and safety margin) can be found in BepInEx\config\com.neojb.blockpredictor.cfg
