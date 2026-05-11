namespace LinkedList;

public class ListNode
{
  public int val;
  public ListNode next;
  public ListNode(int x, ListNode? node = null)
  {
    this.val = x;
    this.next = node!;
  }

  public static ListNode FactoryListNode(List<int> nodes)
  {
    ListNode acc = new ListNode(0);
    ListNode aux = acc;
    foreach (int value in nodes.ToList())
    {
      acc.next = new ListNode(value);
      acc = acc.next;
    }

    return aux.next;
  }
}