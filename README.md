# Current Gameflow
![Game Flow](./GameFlow.drawio.png)

Enemy Skills:
-	Daemon: counter to anger status, once angered, damage x10 until emotion change, if hit with crit then goes back to neutral

	o	before counter, random emotion, if hit with counter to that emotion then counter resets.

	o	emotion changes when health is lowered to 30%, then it changes to fear, resets counter, and gains defense boost 

-	Mushroom: if consecutive sorrow for 2 turns, invulnerable to all attacks for 5 turns

	o	hit with joy before it turns invulnerable, it will change to something else

	o	will change back if its attack misses, is hit with crit, or health is lowered too low

-	Flying Demon: for the turn that is in fear, damage x20

	o	if turn before hit with anger or is a crit, doesn’t change to fear

	o	when in fear, emotion change back to neutral when attack misses

-	Minotaur: (high defense) for cumulative joy turns, damage +0.2% (have to kill fast)

	o	Emotion changes if crit

	o	at 20% health, change emotion to neutral, damage +40%, def +30%


This is a clone of the original private Within repository. This repository was cloned on October 4th, 2025.
