using System;

namespace InventorySystem
{
    public class ItemSorterRobot : Robot
    {
        public const string UrscrTemplate = @"
def move_item_to_shipment_box():
    SBOX_X = 3
    SBOX_Y = 3
    ITEM_X = {0}
    ITEM_Y = 1
    DOWN_Z = 1

    def moveto(x, y, z = 0):
        # move command
        popup(""Moving to"", blocking=False)

end
";

        public void PickUp(uint itemId)
        {
            // insert itemId (x coordinate) into the URScript
            string program = string.Format(UrscrTemplate, itemId);
            SendUrscr(program);
        }
    }
}