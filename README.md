# Easy Slot Filter

Less easy, more simple - as long as you can both read the example and understand how to edit JSON files.

## Example

```jsonc
{
  "Filters": {
    // Set this to the item you want to modify slots for
    "5580223e4bdc2d1c128b457f": {
      // Format is "itemToAdd": "slotName"
      "64748d02d1c009260702b526": "mod_barrel"
      // As BSG has a very large amount of slot names, please
      // validate whether or not you're targeting the correct
      // slot for your desired item.
      //
      // A list of valid slots are:
      //    mod_barrel
      //    mod_bipod
      //    mod_catch
      //    mod_charge
      //    mod_equipment
      //    mod_flashlight
      //    mod_foregrip
      //    mod_gas_block
      //    mod_hammer
      //    mod_handguard
      //    mod_magazine
      //    mod_mount
      //    mod_mount_000
      //    mod_mount_001
      //    mod_mount_002
      //    mod_mount_003
      //    mod_mount_004
      //    mod_muzzle
      //    mod_muzzle_000
      //    mod_muzzle_001
      //    mod_nvg
      //    mod_pistol_grip
      //    mod_pistol_grip_akms
      //    mod_pistolgrip
      //    mod_pistolgrip_000
      //    mod_pistolgrip_001
      //    mod_reciever
      //    mod_scope
      //    mod_scope_000
      //    mod_scope_001
      //    mod_sight_front
      //    mod_sight_rear
      //    mod_stock
      //    mod_stock_000
      //    mod_stock_001
      //    mod_stock_002
      //    mod_stock_akms
      //    mod_stock_axis
      //    mod_tactical
      //    mod_tactical_000
      //    mod_tactical_001
      //    mod_tactical_002
      //    mod_tactical_003
      //    mod_trigger
    }
  }
}
```
