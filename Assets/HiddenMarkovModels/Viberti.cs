using System;
using System.Collections.Generic;

namespace HiddenMarkovModels
{
    public static class VibertiCalculator
    {
        public static Tuple<double, List<string>> Viterbi(
            string[] observations,
            string[] states,
            Dictionary<string, double> startProb,
            Dictionary<string, Dictionary<string, double>> transProb,
            Dictionary<string, Dictionary<string, double>> emitProb)
        {
            var V = new List<Dictionary<string, double>>();
            var path = new Dictionary<string, List<string>>();

            V.Add(new Dictionary<string, double>());
            foreach (var state in states)
            {
                V[0][state] = startProb[state] * emitProb[state][observations[0]];
                path[state] = new List<string> { state };
            }

            for (int t = 1; t < observations.Length; t++)
            {
                V.Add(new Dictionary<string, double>());
                var newPath = new Dictionary<string, List<string>>();

                foreach (var currState in states)
                {
                    double maxProb = double.NegativeInfinity;
                    string prevStateSelected = null;

                    foreach (var prevState in states)
                    {
                        double prob = V[t - 1][prevState] * transProb[prevState][currState] *
                                      emitProb[currState][observations[t]];
                        if (prob > maxProb)
                        {
                            maxProb = prob;
                            prevStateSelected = prevState;
                        }
                    }

                    V[t][currState] = maxProb;
                    newPath[currState] = new List<string>(path[prevStateSelected]) { currState };
                }

                path = newPath;
            }
            double maxFinalProb = double.NegativeInfinity;
            string lastState = null;
            foreach (var state in states)
            {
                if (V[observations.Length - 1][state] > maxFinalProb)
                {
                    maxFinalProb = V[observations.Length - 1][state];
                    lastState = state;
                }
            }
            return Tuple.Create(maxFinalProb, path[lastState]);
        }
    }
}