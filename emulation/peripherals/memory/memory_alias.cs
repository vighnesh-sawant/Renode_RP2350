using Antmicro.Renode.Peripherals.Bus;
using Antmicro.Renode.Core;
using Antmicro.Renode.Logging;

namespace Antmicro.Renode.Peripherals.Memory
{
    public class MemoryAlias :
        IDoubleWordPeripheral,
        IBytePeripheral,
        IWordPeripheral,
        IQuadWordPeripheral,
        IMultibyteWritePeripheral,
        IKnownSize,
        IMemory
    {
        public long Size { get; }

        public MemoryAlias(Machine machine, ulong address, long size)
        {
            this.machine = machine;
            Size = size;
            this.address = address;
        }

        public uint ReadDoubleWord(long offset)
        {
            return machine.SystemBus.ReadDoubleWord(address + (ulong)offset);
        }

        public virtual void WriteDoubleWord(long offset, uint value)
        {
            machine.SystemBus.WriteDoubleWord(address + (ulong)offset, value);
        }

        public byte ReadByte(long offset)
        {
            return machine.SystemBus.ReadByte(address + (ulong)offset);
        }

        public void WriteByte(long offset, byte value)
        {
            machine.SystemBus.WriteByte(address + (ulong)offset, value);
        }

        public ushort ReadWord(long offset)
        {
            return machine.SystemBus.ReadWord(address + (ulong)offset);
        }

        public void WriteWord(long offset, ushort value)
        {
            machine.SystemBus.WriteWord(address + (ulong)offset, value);
        }

        public ulong ReadQuadWord(long offset)
        {
            ulong lo = machine.SystemBus.ReadDoubleWord(address + (ulong)offset);
            ulong hi = machine.SystemBus.ReadDoubleWord(address + (ulong)offset + 4);
            return lo | (hi << 32);
        }

        public void WriteQuadWord(long offset, ulong value)
        {
            machine.SystemBus.WriteDoubleWord(address + (ulong)offset,     (uint)(value & 0xFFFFFFFF));
            machine.SystemBus.WriteDoubleWord(address + (ulong)offset + 4, (uint)(value >> 32));
        }

        public byte[] ReadBytes(long offset, int count, IPeripheral context = null)
        {
            return machine.SystemBus.ReadBytes(address + (ulong)offset, count);
        }

        public void WriteBytes(long offset, byte[] array, int startingIndex, int count, IPeripheral context = null)
        {
            machine.SystemBus.WriteBytes(array, address + (ulong)offset, startingIndex, count);
        }

        public virtual void Reset()
        {
        }

        private Machine machine;
        private ulong address;
    }
}
