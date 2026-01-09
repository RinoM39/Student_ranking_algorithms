using System;

namespace Project_Algorithms
{
    public class RecordRegistry
    {
        private DataLink _anchor;

        public void PrependEntry(int id, string name, string city, double s1, double s2)
        {
            var info = new AcademicRecord(id, name, city, s1, s2);
            var newNode = new DataLink(info);
            if (_anchor != null) { newNode.Forward = _anchor; _anchor.Backward = newNode; }
            _anchor = newNode;
        }

        public void AppendEntry(int id, string name, string city, double s1, double s2)
        {
            var info = new AcademicRecord(id, name, city, s1, s2);
            var newNode = new DataLink(info);
            if (_anchor == null) { _anchor = newNode; return; }
            DataLink pointer = _anchor;
            while (pointer.Forward != null) pointer = pointer.Forward;
            pointer.Forward = newNode;
            newNode.Backward = pointer;
        }

        public void DisplayAll()
        {
            DataLink current = _anchor;
            while (current != null)
            {
                var r = current.Content;
                Console.WriteLine($"[ID: {r.SerialKey}] {r.StudentTitle} - Mean: {r.FinalMean} ({r.Rank})");
                current = current.Forward;
            }
        }

        public void SortByTitle()
        {
            if (_anchor == null) return;
            bool isSwapped;
            do
            {
                isSwapped = false;
                DataLink curr = _anchor;
                while (curr.Forward != null)
                {
                    if (string.Compare(curr.Content.StudentTitle, curr.Forward.Content.StudentTitle) > 0)
                    {
                        var temp = curr.Content; curr.Content = curr.Forward.Content; curr.Forward.Content = temp;
                        isSwapped = true;
                    }
                    curr = curr.Forward;
                }
            } while (isSwapped);
        }

        public void SortByMean()
        {
            if (_anchor == null) return;
            bool swapOccurred;
            do
            {
                swapOccurred = false;
                DataLink p = _anchor;
                while (p.Forward != null)
                {
                    if (p.Content.FinalMean > p.Forward.Content.FinalMean)
                    {
                        var backup = p.Content; p.Content = p.Forward.Content; p.Forward.Content = backup;
                        swapOccurred = true;
                    }
                    p = p.Forward;
                }
            } while (swapOccurred);
        }

        public void FilterByMean(double target) { RecursiveProcess(_anchor, target); }
        private void RecursiveProcess(DataLink node, double val)
        {
            if (node == null) return;
            if (Math.Abs(node.Content.FinalMean - val) < 0.1)
                Console.WriteLine($"Match: {node.Content.StudentTitle} (ID: {node.Content.SerialKey})");
            RecursiveProcess(node.Forward, val);
        }
    }
}