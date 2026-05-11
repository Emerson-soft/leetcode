namespace LinkedList;

public class DeleteDuplicatesSolution
{
  public ListNode DeleteDuplicate(ListNode head)
  {
    IDictionary<int, string> dict = new Dictionary<int, string>();
    ListNode node = new ListNode(0);
    ListNode acc = node;

    while (head != null)
    {
      int val = head.val;
      if (!dict.ContainsKey(val))
      {
        dict.Add(val, val.ToString());
        acc.next = new ListNode(val);
        acc = acc.next;
      }

      if (head != null) head = head.next;
    }
    return node.next;
  }
}