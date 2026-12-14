using System;
using System.Collections.Generic;
using System.Drawing;

namespace SortingAlgorithmVisualizer {
    internal class QuickSort : ISorter {

        private int[] arr;
        private Graphics g;
        private int MaxVal;

        private Action<string> log = message => { };

        Brush WhiteBrush = new SolidBrush(Color.White);
        Brush BlackBrush = new SolidBrush(Color.Black);
        Brush GreenBrush = new SolidBrush(Color.Green);

        private int comparisons = 0;
        private int swaps = 0;

        // Stores the partitions that still need sorting
        private Stack<(int low, int high)> partitions = new();

        public QuickSort( int[] arrIn, Graphics gIn, int MaxValIn, Action<string>? logIn = null ) {
            arr = arrIn;
            g = gIn;
            MaxVal = MaxValIn;

            if ( logIn != null )
                log = logIn;

            if ( arr.Length > 1 )
                partitions.Push((0, arr.Length - 1));
        }

        public void NextStep() {

            if ( partitions.Count == 0 )
                return;

            // Get the next partition
            var (low, high) = partitions.Pop();

            // Partition the array
            int pi = Partition(low, high);

            // Add remaining partitions to the stack
            if ( low < pi - 1 )
                partitions.Push((low, pi - 1));
            else if ( low == pi - 1 )
                DrawBarWrite(low, arr[low]);

            if ( pi + 1 < high )
                partitions.Push((pi + 1, high));
            else if ( high == pi - 1 )
                DrawBarWrite(high, arr[high]);
        }

        private int Partition( int low, int high ) {

            int pivot = arr[high];
            int i = low - 1;

            for ( int j = low; j < high; j++ ) {

                comparisons++;

                if ( arr[j] < pivot ) {

                    i++;

                    if ( i != j ) {
                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;

                        swaps++;

                        DrawBar(i, arr[i]);
                        DrawBar(j, arr[j]);
                    }
                }
            }

            // Move pivot into its final position
            if ( i + 1 != high ) {

                int temp = arr[i + 1];
                arr[i + 1] = arr[high];
                arr[high] = temp;

                swaps++;

                DrawBar(high, arr[high]);
            }

            // Pivot is now in its final sorted position
            DrawBarWrite(i + 1, arr[i + 1]);

            return i + 1;
        }

        private void DrawBar( int position, int height ) {
            g.FillRectangle(BlackBrush, position, 0, 1, MaxVal);
            g.FillRectangle(WhiteBrush, position, MaxVal - height, 1, height);
        }

        private void DrawBarWrite( int position, int height ) {
            g.FillRectangle(BlackBrush, position, 0, 1, MaxVal);
            g.FillRectangle(GreenBrush, position, MaxVal - height, 1, height);
        }

        public bool IsSorted() {

            // All partitions have been completed
            if ( partitions.Count != 0 )
                return false;

            for ( int i = 0; i < arr.Length; i++ ) {
                DrawBarWrite(i, arr[i]);
            }

            log.Invoke($"\nSorted!\nComparisons: {comparisons}\nSwaps: {swaps}");

            return true;
        }

        public void ReDraw() {
            for ( int i = 0; i < arr.Length; i++ ) {
                DrawBar(i, arr[i]);
            }
        }
    }
}