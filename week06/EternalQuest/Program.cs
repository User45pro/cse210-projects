using System;

/*
 * Eternal Quest Program (CSE 210 W06)
 * Extra features: added a NegativeGoal class derived from Goal for habits that
 * subtract points, player levels and ranks in GoalManager (one level per 500
 * points with a level-up message), and whole-number menu validation in ReadInt.
 */

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
