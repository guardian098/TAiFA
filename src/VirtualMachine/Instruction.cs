namespace VirtualMachine;

public readonly record struct Instruction(OpCode Code, int Operand = 0, int Operand2 = 0, int Operand3 = 0);