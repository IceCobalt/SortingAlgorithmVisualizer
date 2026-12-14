
using System;
using System.Drawing;

namespace SortingAlgorithmVisualizer {
    internal class MergeSort : ISorter {

        private int[] arr;
        private Graphics g;
        private int MaxVal;

        private Action<string> log = message => { };

        Brush WhiteBrush = new SolidBrush(Color.White);
        Brush BlackBrush = new SolidBrush(Color.Black);
        Brush GreenBrush = new SolidBrush(Color.Green);

        private int comparisons = 0;
        private int writes = 0;

        // Bottom-up merge sort variables
        private int width = 1;
        private int left = 0;

        public MergeSort( int[] arrIn, Graphics gIn, int MaxValIn, Action<string>? logIn = null ) {
            arr = arrIn;
            g = gIn;
            MaxVal = MaxValIn;

            if ( logIn != null )
                log = logIn;
        }

        public void NextStep() {

            if ( width >= arr.Length )
                return;

            int mid = Math.Min(left + width - 1, arr.Length - 1);
            int right = Math.Min(left + 2 * width - 1, arr.Length - 1);

            // Only merge if a right-hand partition exists
            if ( left + width < arr.Length ) {
                Merge(left, mid, right);
            }

            // Move to the next pair of partitions
            left += 2 * width;

            // Move to the next merge width when this pass is finished
            if ( left + width >= arr.Length ) {
                width *= 2;
                left = 0;
            }
        }

        private void Merge( int low, int mid, int high ) {

            int n1 = mid - low + 1;
            int n2 = high - mid;

            int[] leftArr = new int[n1];
            int[] rightArr = new int[n2];

            // Copy both partitions
            for ( int i = 0; i < n1; i++ )
                leftArr[i] = arr[low + i];

            for ( int j = 0; j < n2; j++ )
                rightArr[j] = arr[mid + 1 + j];

            int x = 0;
            int y = 0;
            int k = low;

            // Merge the two sorted partitions
            while ( x < n1 && y < n2 ) {

                comparisons++;

                if ( leftArr[x] <= rightArr[y] ) {
                    arr[k] = leftArr[x];
                    x++;
                } else {
                    arr[k] = rightArr[y];
                    y++;
                }

                writes++;
                DrawBar(k, arr[k]);
                k++;
            }

            // Copy remaining elements from left partition
            while ( x < n1 ) {
                arr[k] = leftArr[x];
                x++;

                writes++;
                DrawBar(k, arr[k]);
                k++;
            }

            // Copy remaining elements from right partition
            while ( y < n2 ) {
                arr[k] = rightArr[y];
                y++;

                writes++;
                DrawBar(k, arr[k]);
                k++;
            }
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

            // All merge passes have finished
            if ( width < arr.Length )
                return false;

            // Turn everything green
            for ( int i = 0; i < arr.Length; i++ ) {
                DrawBarWrite(i, arr[i]);
            }

            log.Invoke(
                $"\nSorted!\nComparisons: {comparisons}\nWrites: {writes}"
            );

            return true;
        }

        public void ReDraw() {
            for ( int i = 0; i < arr.Length; i++ ) {
                DrawBar(i, arr[i]);
            }
        }
    }
}
