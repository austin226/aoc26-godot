using System;
using System.Collections.Generic;
using aoc26godot.Days.Microwave;

namespace aoc26godot.Days
{
    namespace Microwave
    {
        internal interface IButton
        {
            int Press(int state);

            static IButton FromString(string s)
            {
                switch (s)
                {
                    case "[oct]":
                        return new OctButton();
                    case "[bksp]":
                        return new BkspButton();
                }

                var isMult = false;
                var isDiv = false;
                var isReplace = false;
                var num1 = "";
                var num2 = "";
                for (var i = 1; i < s.Length - 1; i++)
                {
                    var c = s[i];
                    if (i == 1)
                    {
                        switch (c)
                        {
                            case '*':
                                isMult = true;
                                continue;
                            case '/':
                                isDiv = true;
                                continue;
                        }
                    }

                    if (c is '-' or '>')
                    {
                        isReplace = true;
                        continue;
                    }

                    if (isReplace)
                    {
                        num2 += c;
                    }
                    else
                    {
                        num1 += c;
                    }
                }

                if (isMult)
                {
                    return new MultButton(int.Parse(num1));
                }

                if (isDiv)
                {
                    return new DivButton(int.Parse(num1));
                }

                if (isReplace)
                {
                    return new ReplaceButton(int.Parse(num1), int.Parse(num2));
                }

                return new NumButton(int.Parse(num1));
            }
        }

        internal class NumButton(int num) : IButton
        {
            public int Press(int state)
            {
                if (state == 0) return num;

                var s = state + num.ToString();
                return int.Parse(s);
            }
        }

        internal class MultButton(int num) : IButton
        {
            public int Press(int state)
            {
                return state * num;
            }
        }

        internal class DivButton(int num) : IButton
        {
            public int Press(int state)
            {
                if (num == 0) return 0;
                return state / num;
            }
        }

        internal class ReplaceButton(int a, int b) : IButton
        {
            public int Press(int state)
            {
                var s = state.ToString().Replace(a.ToString(), b.ToString());
                return int.Parse(s);
            }
        }

        internal class OctButton : IButton
        {
            public int Press(int state)
            {
                var octStr = Convert.ToString(state, 8);
                return int.Parse(octStr);
            }
        }

        internal class BkspButton : IButton
        {
            public int Press(int state)
            {
                if (state == 0) return 0;
                var s = state.ToString();
                var s1 = s[..^1];
                return int.Parse(s1);
            }
        }
    }

    public partial class Day05 : Day
    {
        protected override int DayNumber => 5;

        protected override int Part1(string input)
        {
            var buttonStrings = input.Split(" ");
            List<IButton> buttons = [];
            foreach (var buttonString in buttonStrings)
            {
                buttons.Add(IButton.FromString(buttonString));
            }
            
            // TODO now that we have the buttons, find the numbers
            return -1;
        }

        protected override int Part2(string input)
        {
            return -1;
        }
    }
}