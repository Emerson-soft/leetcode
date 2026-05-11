namespace LinkedList;


public class MergeTwoListsSolution
{
  public static ListNode MergeTwoLists(ListNode list1, ListNode list2)  
  {
    List<int> colletion = [];
    ListNode aux = new ListNode(0);
    ListNode acc = aux;

    while (list1 != null || list2 != null)
    {
      colletion.Add(list1.val);
      colletion.Add(list2.val);

      if (list1 != null) list1 = list1.next;
      if (list2 != null) list2 = list2.next;
    }

    foreach (var value in colletion.OrderBy(x => x).ToList())
    {
      acc.next = new ListNode(value);
      acc = acc.next;
    }

    return aux.next;
  }

  public static ListNode MergeTwoLists2(ListNode list1, ListNode list2)
  {
    return list1;
  }
}