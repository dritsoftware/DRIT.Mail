# Unit Test Plan — Coverage Gaps (Whole Project)

**Source:** `TestResults\24c0fd81-205e-46ef-b7a9-47017a767879\tamas_DRITWKS01_2026-03-23.16_40_55.coverage`  
**Generated from:** `DRIT.Mail.dll`  
**Framework:** MSTest · .NET Framework 4.8  
**Suggested test project:** `DRIT.Mail.Pst.UnitTest`

---

## 1 · Overall Coverage Snapshot

| Metric | Value |
|---|---|
| Block coverage | **53.74 %** (16,693 covered / 14,369 not covered) |
| Line coverage | **52.81 %** (14,163 covered / 12,505 not covered / 152 partial) |
| Functions with gaps | **2,736 of 5,132** |
| Source files with gaps | **294** |

---

## 2 · Gap Summary by Layer

| Priority | Layer / Namespace prefix | Uncovered blocks | Uncovered lines | Fns with gaps |
|---|---|---|---|---|
| P1 | `Pst.Structures` | 15 | 15 | 3 |
| P2 | `Pst.API` | 65 | 63 | 18 |
| P3 | `Pst.Algorithms` | 36 | 57 | 11 |
| P4 | `Pst.Shared.*` | ~680 | ~550 | 194 |
| P5 | `Pst.NDBLayer.*` | ~530 | ~420 | 89 |
| P6 | `Pst.LTPLayer.*` | ~750 | ~550 | 183 |
| P7 | `Pst.PhysicalLayout.*` | ~1,050 | ~800 | 120 |
| P8 | `Pst.Mapi.API.*` | ~560 | ~530 | 120 |
| P9 | `Pst.MessagingLayer.*` | ~1,050 | ~900 | 168 |
| P10 | `Pst.Folders.*` | ~1,220 | ~1,100 | 178 |
| P11 | `Pst.Mapi.*` (core) | ~5,900 | ~4,800 | 1,326 |
| P12 | `Pst.Tnef.*` | ~185 | ~185 | 55 |
| P13 | `Pst.NamePropertyLookup.*` | 8 | 7 | 3 |

> **Reading guide:** each section below lists every type with uncovered blocks, the specific uncovered  
> functions and their uncovered source lines, and one or more named test cases to add.  
> `[blk:N]` = blocks not covered · `[L:n,n,…]` = first uncovered line number(s).

---

## P1 · Structures — `Pst\Structures\`

**Suggested test class:** `DRIT.Mail.Pst.UnitTest.Pst.Structures.PstEntryIdTests`  
*(No existing tests for this type.)*

### `PstEntryId` — `Pst\Structures\PstEntryId.cs`

| Function | Blk | Uncovered lines |
|---|---|---|
| `PstEntryId(byte[])` | 3 | 23–26 |
| `Read(byte[])` | 6 | 29–34 |
| `Read(BinaryReader)` | 6 | 37–41 |

> `PstEntryId(Guid, NodeID)`, `ToByteArray()`, and `Write(BinaryWriter)` are also uncovered  
> (see the dedicated single-file plan at `Pst\Structures\PstEntryIdTestPlan.md`).

**Test cases to add:**

| Test name | Verifies |
|---|---|
| `Constructor_ByteArray_ReadsFlagsCorrectly` | `Flags` at bytes 0–3 |
| `Constructor_ByteArray_ReadsUidCorrectly` | `Uid` (16-byte Guid) at bytes 4–19 |
| `Constructor_ByteArray_ReadsNidCorrectly` | `Nid` uint32 at bytes 20–23 |
| `Read_ByteArray_OverwritesExistingFields` | Calling `Read(byte[])` on existing instance replaces all fields |
| `Read_BinaryReader_AllFields` | Direct `BinaryReader` path reads Flags/Uid/Nid correctly |
| `Constructor_GuidNodeId_FlagsAlwaysZero` | `Flags == 0` after `PstEntryId(guid, nid)` |
| `ToByteArray_RoundTrip` | Serialize then deserialize yields identical object |
| `Write_FieldsAtCorrectByteOffsets` | Bytes 0–3 Flags, 4–19 Uid, 20–23 Nid |

---

## P2 · API — `Pst\API\`

### `MessageStore` — `Pst\API\MessageStore.cs`

| Function | Blk | Uncovered lines |
|---|---|---|
| `get_SubTreeEntryId` | 9 | 203–210 |
| `From(AbstractPstMessageStore, AbstractPstMessageStore)` | 6 | 62–66 |
| `get_RootMailboxFolderNid` | 5 | 175–177 |
| `get_SearchFolderNid` | 5 | 189–191 |
| `get_CommonViewsNid` | 5 | 102–104 |
| `get_DeletedItemsFolderNid` | 5 | 71–73 |
| `get_DisplayName` | 4 | 89–91 |
| `EnsureRecordKey` | 4 | 165–167 |
| `get_PasswordHash` | 4 | 123–125 |
| `get_RecordKey` (partial) | 1 | 145–146 |

**Test cases to add** *(suggested class: `MessageStoreTests` — already exists, extend it)*:

| Test name | Verifies |
|---|---|
| `SubTreeEntryId_WhenIpmSubTreeEntryIdIsNull_ReturnsNull` | `null` guard branch on L205 |
| `SubTreeEntryId_WhenSet_ReturnsCorrectNid` | Non-null path L209 |
| `From_SetsupMessageStoreCorrectly` | Factory method wires both stores |
| `RootMailboxFolderNid_Get_ReturnsNidFromEntryId` | Deserialises PstEntryId from IpmSubTreeEntryId |
| `SearchFolderNid_Get_ReturnsNidFromEntryId` | Same for FinderEntryId |
| `CommonViewsNid_Get_ReturnsNidFromEntryId` | Same for CommonViewsEntryId |
| `DeletedItemsFolderNid_Get_ReturnsNidFromEntryId` | Same for IpmWastebasketEntryId |
| `DisplayName_Get_ReturnsStoredValue` | Reads DisplayName from inner store |
| `EnsureRecordKey_WhenNotSet_GeneratesAndPersists` | Creates new Guid when RecordKey is null |
| `EnsureRecordKey_WhenAlreadySet_ReturnsExisting` | Returns existing without changing it |
| `PasswordHash_Get_ReturnsStoredValue` | Reads PstPassword |
| `RecordKey_WhenByteArrayIsNull_ReturnsNull` | Null byte array path |

---

### `MessageStoreValidator` — `Pst\API\MessageStoreValidator.cs`

| Function | Blk | Uncovered lines |
|---|---|---|
| `MessageStoreValidator(MessageStore)` | 2 | 16–19 |
| `GetValidationErrors()` | 8 | 28–39 |

**Test cases to add** *(suggested class: `MessageStoreValidatorTests`)*:

| Test name | Verifies |
|---|---|
| `Constructor_StoresMessageStore` | Field assignment |
| `GetValidationErrors_ValidStore_ReturnsNoErrors` | Happy path |
| `GetValidationErrors_MissingDisplayName_ReturnsError` | Validation rule branch |
| `GetValidationErrors_MissingRecordKey_ReturnsError` | RecordKey null branch |

---

### `PstAttachmentList` — `Pst\API\PstAttachmentList.cs`

| Function | Blk | Uncovered lines |
|---|---|---|
| `AddFromFile(string)` | 2 | 25–26 |
| `Create()` | 2 | 35–36 |
| `GetByLongFileName(string)` | 2 | 46–47 |
| `GetByNumber(int)` | 2 | 57–58 |

**Test cases to add** *(suggested class: `PstAttachmentListTests`)*:

| Test name | Verifies |
|---|---|
| `AddFromFile_AppendsAttachment` | New attachment in list |
| `Create_ReturnsEmptyList` | Factory returns non-null empty list |
| `GetByLongFileName_ExistingFile_ReturnsAttachment` | Positive match |
| `GetByLongFileName_MissingFile_ReturnsNull` | Negative match / null path |
| `GetByNumber_ValidIndex_ReturnsAttachment` | Index lookup |
| `GetByNumber_InvalidIndex_ReturnsNull` | Out-of-range path |

---

### `PstContact` — `Pst\API\PstContact.cs`

| Function | Blk | Uncovered lines |
|---|---|---|
| `CreateNew(PstMapiContact)` | 4 | 32–36 |

**Test cases to add** *(add to existing `PstContactTests`)*:

| Test name | Verifies |
|---|---|
| `CreateNew_MapsContactProperties` | All mapped property values |

---

### `PstAppointment` — `Pst\API\PstAppointment.cs`

| Function | Blk | Uncovered lines |
|---|---|---|
| `PstAppointment(PstMapiAppointment)` | 2 | 21–24 |

**Test cases to add** *(add to existing `AppointmentTests`)*:

| Test name | Verifies |
|---|---|
| `Constructor_SetsInnerAppointment` | Inner reference is stored |

---

## P3 · Algorithms — `Pst\Algorithms\`

### `DecodingStream` — `Pst\Algorithms\DecodingStream.cs`

| Function | Blk | Uncovered lines |
|---|---|---|
| `Flush()` | 2 | 16–18 |
| `SetLength(long)` | 2 | 26–28 |
| `ReadByte()` | 3 | 31–33 |
| `ReadCompressibleEncodedByte(Stream)` | 4 | 36–41 |
| `ReadCompressibleEncodedBytes(Stream,int)` | 4 | 44–49 |
| `get_CanWrite` | 2 | 90–92 |
| `get_Length` | 3 | 98–100 |
| `set_Position` | 2 | 110–112 |

**Test cases to add** *(add to existing `DecodingStreamTests`)*:

| Test name | Verifies |
|---|---|
| `Flush_ThrowsNotSupportedException` | Write-mode guard |
| `SetLength_ThrowsNotSupportedException` | Write-mode guard |
| `ReadByte_ReturnsSingleDecodedByte` | L31–33 decode byte |
| `ReadCompressibleEncodedByte_ReturnsDecodedByte` | Single-byte decode path |
| `ReadCompressibleEncodedBytes_ReturnsDecodedArray` | Multi-byte decode path |
| `CanWrite_ReturnsFalse` | Property always returns `false` |
| `Length_ReturnsUnderlyingStreamLength` | Delegates to inner stream |
| `Position_Set_ThrowsOrDelegates` | Write/seek guard |

---

### `CompressibleEncoder` — `Pst\Algorithms\CompressibleEncoder.cs`

| Function | Blk | Uncovered lines |
|---|---|---|
| `GetDecoded(byte[])` | 5 | 38–47 |

**Test cases to add** *(add to existing `CompressibleEncoderTests`)*:

| Test name | Verifies |
|---|---|
| `GetDecoded_ReturnsOriginalBytes` | Round-trip encode→decode |
| `GetDecoded_EmptyArray_ReturnsEmpty` | Edge case: empty input |

---

### `PermutativeAndCyclicEncoding` — `Pst\Algorithms\PermutativeAndCyclicEncoding.cs`

| Function | Blk | Uncovered lines |
|---|---|---|
| `CryptPermute(byte[], uint, bool)` | 7 | 142–156 |
| `CryptCyclic(byte[], uint, ulong)` | 4 | 168–190 |

**Test cases to add** *(suggested class: `PermutativeAndCyclicEncodingTests`)*:

| Test name | Verifies |
|---|---|
| `CryptPermute_Encode_ProducesExpectedBytes` | Encode=`true` branch |
| `CryptPermute_Decode_InvertsEncode` | Encode=`false` round-trip |
| `CryptCyclic_ProducesExpectedBytes` | Known XOR-key output |

---

### `CLZF` — `Pst\Mapi\Algorithms\CLZF.cs`

| Function | Blk | Uncovered lines |
|---|---|---|
| `Compress(byte[],int)` / `Decompress` | 59 total | 141 uncovered lines |

**Test cases to add** *(suggested class: `CLZFTests`)*:

| Test name | Verifies |
|---|---|
| `Compress_SmallInput_ProducesCompressedBytes` | Basic compress |
| `Decompress_CompressedBytes_RestoresOriginal` | Round-trip |
| `Compress_EmptyInput_ReturnsEmpty` | Edge case |
| `Decompress_InvalidInput_ThrowsOrReturnsEmpty` | Error branch |

---

## P4 · Shared — `Pst\Shared\`

### `BoundStream` — `Pst\Shared\IO\BoundStream.cs` `[114 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `Read(byte[],int,int)` | 32 | 73–112 |
| `Seek(long,SeekOrigin)` | 22 | 121–145 |
| `Write(byte[],int,int)` | 18 | 150–175 |
| `get_Length`, `get_CanRead/Write/Seek` | 9 | 30–50 |

**Test cases to add** *(suggested class: `BoundStreamTests`)*:

| Test name | Verifies |
|---|---|
| `Read_WithinBounds_ReturnsBytes` | Normal read |
| `Read_PastBound_ClampsToBoundary` | Overflow clamping |
| `Seek_FromBegin_SetsPosition` | SeekOrigin.Begin |
| `Seek_FromCurrent_OffsetsByPosition` | SeekOrigin.Current |
| `Seek_FromEnd_CalculatesCorrectly` | SeekOrigin.End |
| `Write_WithinBounds_WritesBytes` | Normal write |
| `Write_PastBound_ThrowsOrClamps` | Overflow handling |
| `Length_ReturnsConstrainedLength` | Property |
| `CanRead_ReturnsTrue` | Property |
| `CanSeek_ReturnsTrue` | Property |
| `CanWrite_ReturnsTrue` | Property |

---

### `ChainedStream` — `Pst\Shared\IO\ChainedStream.cs` `[114 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `Read(byte[],int,int)` | 34 | 38–90 |
| `CheckDisposed()` | 2 | 120–128 |
| `ValidateArguments(byte[],int,int)` | 8 | 140–164 |
| `get_Length`, `get_Position` | 14 | 168–198 |

**Test cases to add** *(suggested class: `ChainedStreamTests`)*:

| Test name | Verifies |
|---|---|
| `Read_SpansTwoStreams_ReturnsCorrectBytes` | Cross-stream read |
| `Read_ExactlyOneStream_ReturnsCorrectBytes` | Single-stream read |
| `Read_AfterDispose_ThrowsObjectDisposed` | `CheckDisposed` branch |
| `Read_NullBuffer_ThrowsArgumentNull` | `ValidateArguments` null guard |
| `Read_NegativeOffset_ThrowsArgumentOutOfRange` | Offset guard |
| `Read_CountTooLarge_ThrowsArgumentOutOfRange` | Count guard |
| `Length_SumOfAllStreams` | Aggregated length |
| `Position_Get_ReturnsCurrentOffset` | Position tracking |

---

### `BinaryReaderExtensions` — `Pst\Shared\IO\BinaryReaderExtensions.cs` `[63 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `ReadNullTerminatedASCIIString` | 19 | 15–42 |
| `ReadNullTerminatedString` | 18 | 49–77 |
| `ReadGuid` | 14 | 84–96 |
| `ReadBytes(count)` overloads | 12 | 103+ |

**Test cases to add** *(suggested class: `BinaryReaderExtensionsTests`)*:

| Test name | Verifies |
|---|---|
| `ReadNullTerminatedASCIIString_ReadsUpToNullByte` | Null-terminator stop |
| `ReadNullTerminatedASCIIString_EmptyString_ReturnsEmpty` | Zero-length |
| `ReadNullTerminatedString_UnicodeEncoding_ReadsCorrectly` | Encoding respect |
| `ReadGuid_Returns16ByteGuid` | Guid reconstruction |

---

### `BinaryWriterExtensions` — `Pst\Shared\IO\BinaryWriterExtensions.cs` `[11 blk]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `WriteNullTerminatedString` | 5 | 22–28 |
| `WriteNullTerminatedASCIIString` | 6 | 32–35 |

**Test cases to add** *(suggested class: `BinaryWriterExtensionsTests`)*:

| Test name | Verifies |
|---|---|
| `WriteNullTerminatedString_WritesTextPlusNullByte` | Encoding + null terminator |
| `WriteNullTerminatedASCIIString_WritesASCIIPlusNull` | ASCII + null terminator |

---

### `HexConversion` — `Pst\Shared\Encodings\HexConversion.cs` `[119 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `ToHexString(byte[])` | 42 | varies |
| `FromHexString(string)` | 40 | varies |
| `IsHexChar(char)` | 14 | varies |
| `NibbleToHex(byte)` | 13 | varies |

**Test cases to add** *(suggested class: `HexConversionTests`)*:

| Test name | Verifies |
|---|---|
| `ToHexString_KnownBytes_ReturnsExpectedHex` | `{0xDE,0xAD}` → `"DEAD"` |
| `ToHexString_EmptyArray_ReturnsEmpty` | Edge case |
| `FromHexString_ValidHex_ReturnsBytes` | `"DEAD"` → `{0xDE,0xAD}` |
| `FromHexString_OddLength_ThrowsOrHandles` | Error branch |
| `FromHexString_InvalidChars_Throws` | Invalid character branch |
| `IsHexChar_ValidChars_ReturnsTrue` | `0–9`, `a–f`, `A–F` |
| `IsHexChar_InvalidChar_ReturnsFalse` | `'G'`, `' '` |
| `NibbleToHex_LowerNibble_ReturnsCorrectChar` | 0–15 → `'0'–'F'` |

---

### `BitHelper` — `Pst\Shared\Bytes\BitHelper.cs` `[56 fns fully uncovered]`

All methods are uncovered. **Suggested class:** `BitHelperTests`.

| Test name | Verifies |
|---|---|
| `GetBit_AtPosition_ReturnsCorrectBit` | Single bit extraction |
| `SetBit_AtPosition_SetsCorrectly` | Single bit mutation |
| `ClearBit_AtPosition_ClearsCorrectly` | Single bit clear |
| `GetBits_Range_ReturnsCorrectValue` | Multi-bit extraction |
| `SetBits_Range_SetsCorrectly` | Multi-bit mutation |

---

### `BitArrayExtensions` — `Pst\Shared\Bytes\BitArrayExtensions.cs` `[63 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `ToByteArray` | 23 | varies |
| `SetBitsFromByteArray` | 21 | varies |
| `GetBit/SetBit` overloads | 19 | varies |

**Test cases to add** *(suggested class: `BitArrayExtensionsTests`)*:

| Test name | Verifies |
|---|---|
| `ToByteArray_KnownBits_ReturnsExpectedBytes` | Bit → byte packing |
| `SetBitsFromByteArray_PopulatesBitArray` | Byte → bit unpacking |
| `ToByteArray_RoundTrip` | Symmetry |

---

### `BitManipulation` — `Pst\Shared\Bytes\BitManipulation.cs` `[62 blk]`

All 18 functions are uncovered. **Suggested class:** `BitManipulationTests`.

| Test name | Verifies |
|---|---|
| `GetBits_KnownInput_ReturnsExpected` | Mask + shift extraction |
| `SetBits_KnownInput_SetsExpected` | Mask + shift insertion |
| `GetBits_ZeroLength_ReturnsZero` | Edge: zero-width field |

---

### `BitInfo` — `Pst\Shared\Bytes\BitInfo.cs` `[11 blk]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `BitInfo(byte)` | 3 | 15–18 |
| `set_Item(int,bool)` | 8 | 61–70 |

**Test cases to add** *(add to existing coverage)*:

| Test name | Verifies |
|---|---|
| `Constructor_ByteValue_SetsCorrectBits` | Bit initialisation from byte |
| `SetItem_TrueBit_SetsCorrectly` | Set bit to 1 |
| `SetItem_FalseBit_ClearsCorrectly` | Set bit to 0 |

---

### `Md5Hasher` — `Pst\Shared\Security\Md5Hasher.cs` `[12 blk]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `GetMd5HexHash(string)` | 5 | 9–13 |
| `GetMd5HexHash(byte[])` | 7 | 16–23 |

**Test cases to add** *(suggested class: `Md5HasherTests`)*:

| Test name | Verifies |
|---|---|
| `GetMd5HexHash_KnownString_ReturnsExpectedHash` | `""` → known MD5 |
| `GetMd5HexHash_KnownByteArray_ReturnsExpectedHash` | Byte-array overload |

---

### `Crc32` — `Pst\Shared\Algorithms\Crc32.cs` `[10 blk]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `Compute(byte[])` | 2 | 32 |
| `Compute(byte[],int,int)` | 5 | 39–41 |
| `Compute(Stream)` | 3 | 51–58 |

**Test cases to add** *(add to existing `CRC32Tests`)*:

| Test name | Verifies |
|---|---|
| `Compute_ByteArray_ReturnsExpectedCrc` | Simple overload |
| `Compute_ByteArrayWithOffsetAndLength_ReturnsCorrectCrc` | Partial-array overload |
| `Compute_Stream_ReturnsExpectedCrc` | Stream overload |

---

### `ArrayExtensions` — `Pst\Shared\Collections\ArrayExtensions.cs` `[13 blk]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `BlockCopy<T>(T[],int,int)` | 3 | 20–22 |
| `BlockCopy<T>(T[],int,int,bool)` | 9 | 34–53 |

**Test cases to add** *(suggested class: `ArrayExtensionsTests`)*:

| Test name | Verifies |
|---|---|
| `BlockCopy_ValidRange_ReturnsCopiedSlice` | Offset + length slice |
| `BlockCopy_WithReverse_ReversesSlice` | `reverse=true` |
| `BlockCopy_ZeroLength_ReturnsEmpty` | Edge case |

---

### `IEnumerableExtensions` — `Pst\Shared\Linq\IEnumerableExtensions.cs` `[10 blk]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `In<T>(T,T[])` | 2 | 87 |
| `In<T>(T,IEnumerable<T>)` | 8 | 101–112 |

**Test cases to add** *(suggested class: `IEnumerableExtensionsTests`)*:

| Test name | Verifies |
|---|---|
| `In_ValueInArray_ReturnsTrue` | Positive match |
| `In_ValueNotInArray_ReturnsFalse` | Negative match |
| `In_ValueInEnumerable_ReturnsTrue` | IEnumerable overload |

---

### `ResourceHelper` — `Pst\Shared\Reflection\ResourceHelper.cs` `[8 blk]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `ReadString(string)` | 8 | 14–22 |

**Test cases to add** *(suggested class: `ResourceHelperTests`)*:

| Test name | Verifies |
|---|---|
| `ReadString_KnownResource_ReturnsContent` | Known embedded resource |
| `ReadString_UnknownResource_ThrowsOrReturnsNull` | Missing resource path |

---

### `TreeNode<T>` / `Tree<T>` — `Pst\Shared\Collections\Tree\` `[57 + 12 blk]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `GetDepthFirstChildrenEnumerator` (MoveNext) | 16 | 73–81 |
| `GetParents` (MoveNext) | 7 | 111–118 |
| `Tree(IEnumerable<TreeNode<T>>)` | 3 | 17–20 |
| `GetNodesExcludeBranch` | 5 | 53–55 |
| `Clear()` | 2 | 35–37 |

**Test cases to add** *(suggested class: `TreeNodeTests`)*:

| Test name | Verifies |
|---|---|
| `GetDepthFirstChildren_MultiLevel_ReturnsAllDescendants` | Enumerator moves through children |
| `GetParents_ChildNode_ReturnsAllAncestors` | Traverses upward |
| `Tree_FromCollection_ContainsAllNodes` | Constructor wires nodes |
| `GetNodesExcludeBranch_ExcludesDescendants` | Branch exclusion |
| `Clear_RemovesAllNodes` | Tree is empty after clear |

---

### `DateTimeConvert` — `Pst\Shared\Date\DateTimeConvert.cs` `[11 blk]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `ConvertToDateTimeFromMinutesSince1601(uint)` | 5 | 12–14 |
| `ConvertToMinutesSince1601(DateTime)` | 6 | 17–20 |

**Test cases to add** *(suggested class: `DateTimeConvertTests`)*:

| Test name | Verifies |
|---|---|
| `ConvertToDateTimeFromMinutes_KnownValue_ReturnsExpected` | Epoch baseline |
| `ConvertToMinutesSince1601_KnownDate_ReturnsExpected` | Minutes from 1601-01-01 |
| `RoundTrip_PreservesDateTime` | Convert → invert → same value |

---

### `IntRange.GetItems` — `Pst\Shared\IntRange.cs` `[7 blk]`

**Test cases to add** *(add to existing coverage)*:

| Test name | Verifies |
|---|---|
| `GetItems_ValidRange_ReturnsAllIntegers` | Enumerator yields every int in [start, end] |
| `GetItems_EmptyRange_YieldsNothing` | Start == End edge case |

---

## P5 · NDBLayer — `Pst\NDBLayer\`

### `BtPagesManager` — `Pst\NDBLayer\BtPagesManager.cs` `[139 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `BuildNodeBtPages()` (partial 21%) | 40 | 168–230 |
| `BuildBlockBtPages()` | 24 | various |
| `GetOrCreateNodeBTEntry` | 15 | various |
| `GetOrCreateBlockBTEntry` | 14 | various |
| `SplitPage` overloads | 30+ | various |

**Test cases to add** *(add to existing `BtPagesManagerTests`)*:

| Test name | Verifies |
|---|---|
| `BuildNodeBtPages_MultipleNodes_BuildsCorrectTree` | Tree structure |
| `BuildBlockBtPages_MultipleBlocks_BuildsCorrectTree` | Block BT structure |
| `SplitPage_OverflowedPage_CreatesIntermediatePage` | Split logic |
| `GetOrCreateNodeBTEntry_ExistingEntry_ReturnsExisting` | No-duplicate insertion |

---

### `AbstractNodeDatabase` — `Pst\NDBLayer\AbstractNodeDatabase.cs` `[partial]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `GetDataBlockBids` (MoveNext, 28%) | 38 | 470–510 |
| `GetSubSLBlocks` (MoveNext, 44%) | 28 | 520–560 |
| `WriteBlockData` (50%) | 7 | various |
| `GetBlockStream` (37%) | 17 | 299–315 |
| `GetSingleBlockDataStream` (44%) | 10 | various |

**Test cases to add** *(add to existing node database tests)*:

| Test name | Verifies |
|---|---|
| `GetDataBlockBids_LargeXBlock_YieldsAllBids` | Multi-level XBlock traversal |
| `GetSubSLBlocks_NestedSubnodes_ReturnsAll` | Recursive subnode blocks |
| `WriteBlockData_MultipleStreams_WritesAllData` | Multi-stream write path |
| `GetBlockStream_CompressedBlock_DecompresesCorrectly` | Compressed block path |
| `GetBlockStream_UncompressedBlock_ReadsDirectly` | Uncompressed block path |

---

### `NodeDatabaseValidator` — partial (33% block coverage)

| Function | Blk | Key uncovered lines |
|---|---|---|
| `Validate()` (partial 33%) | 26 | various |

**Test cases to add** *(add to existing `NodeDatabaseValidatorTests`)*:

| Test name | Verifies |
|---|---|
| `Validate_CorruptedNBTEntry_ReportsError` | Error path |
| `Validate_OrphanedBlock_ReportsError` | Missing BBT entry |
| `Validate_ConsistentDatabase_ReturnsNoErrors` | Clean database |

---

## P6 · LTPLayer — `Pst\LTPLayer\`

### `HeapOnNodeBlock` — `Pst\LTPLayer\HeapOnNode\HeapOnNodeBlock.cs` `[132 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `GetHeapFillLevel(int)` (partial 4%) | 71 | all branches |
| `GetRange(uint)` (partial 40%) | 6 | various |
| `Allocate(int)` | 14 | various |
| `Free(HeapID)` | 12 | various |

**Test cases to add** *(add to existing `HeapOnNodeBlockTests`)*:

| Test name | Verifies |
|---|---|
| `GetHeapFillLevel_FullBlock_ReturnsHigh` | Fill level 3 (FULL) |
| `GetHeapFillLevel_EmptyBlock_ReturnsEmpty` | Fill level 0 |
| `GetHeapFillLevel_PartialBlock_ReturnsCorrectLevel` | Fill levels 1 and 2 |
| `GetRange_ValidHeapId_ReturnsByteRange` | Normal allocation |
| `GetRange_InvalidHeapId_Throws` | Error guard |
| `Allocate_FitsInBlock_ReturnsHeapId` | New allocation |
| `Free_ValidHeapId_ReleasesMemory` | Deallocation |

---

### `AbstractHeapOnNodeReaderWriter` — `Pst\LTPLayer\HeapOnNode\AbstractHeapOnNodeReaderWriter.cs` `[55 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `SetValue(HeapID, byte[])` | 18 | various |
| `AllocateAndSetValue(byte[])` | 12 | various |
| `Free(HeapID)` | 10 | various |
| `GetValue(HeapID)` | 15 | various |

**Test cases to add** *(suggested class: `AbstractHeapOnNodeReaderWriterTests`)*:

| Test name | Verifies |
|---|---|
| `SetValue_UpdatesExistingSlot` | Overwrites existing heap entry |
| `AllocateAndSetValue_NewEntry_ReturnsHeapId` | Allocation + write |
| `Free_ValidHeapId_RemovesEntry` | Deallocation |
| `GetValue_AfterSet_ReturnsCorrectBytes` | Round-trip |

---

### `HeapOnNodeReaderWriter` — `Pst\LTPLayer\HeapOnNode\HeapOnNodeReaderWriter.cs` `[51 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `IsBlockDataZLibCompressed(Stream)` (partial 41%) | 13 | various |
| `ReadHeapOnNode(Stream)` | 16 | various |
| `WriteHeapOnNode(Stream)` | 12 | various |

**Test cases to add**:

| Test name | Verifies |
|---|---|
| `IsBlockDataZLibCompressed_CompressedData_ReturnsTrue` | ZLib magic bytes detection |
| `IsBlockDataZLibCompressed_UncompressedData_ReturnsFalse` | Non-ZLib path |
| `ReadHeapOnNode_Valid_ReturnsHeapOnNode` | Full deserialization path |
| `WriteAndRead_RoundTrip` | Serialize → deserialize |

---

### `BTreeOnHeapReaderWriter` — `Pst\LTPLayer\BTreeOnHeap\BTreeOnHeapReaderWriter.cs` `[63 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `AddEntry(byte[],byte[])` (partial 41%) | 10 | various |
| `ValidateHeader()` (partial 43%) | 13 | various |
| `RemoveEntry(byte[])` | 14 | various |
| `FindEntry(byte[])` | 12 | various |
| `GetAllEntries()` | 14 | various |

**Test cases to add** *(add to existing `BTreeOnHeapTests`)*:

| Test name | Verifies |
|---|---|
| `AddEntry_NewKey_InsertsSuccessfully` | Insert path |
| `AddEntry_DuplicateKey_ThrowsOrUpdates` | Duplicate key branch |
| `RemoveEntry_ExistingKey_RemovesEntry` | Delete path |
| `RemoveEntry_MissingKey_ThrowsOrNoOps` | Missing key branch |
| `FindEntry_ExistingKey_ReturnsValue` | Lookup hit |
| `FindEntry_MissingKey_ReturnsNull` | Lookup miss |
| `GetAllEntries_NonEmptyTree_ReturnsAll` | Full iteration |

---

### `IndexBTHRecordCollection` — partial (22%)

| Function | Blk | Uncovered lines |
|---|---|---|
| Constructor | 17 | split/merge paths |

**Test cases to add**:

| Test name | Verifies |
|---|---|
| `Constructor_LargeRecords_SplitsCorrectly` | Split-on-overflow path |
| `Constructor_SmallRecords_NoSplit` | No-split path |

---

### `PropertyContextReaderWriter` — `Pst\LTPLayer\PropertyContext\PropertyContextReaderWriter.cs` `[111 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `SetFitsInFourBytesValueOnRecord` (partial 33%) | 8 | various |
| `SetVariableLengthValue` | 18 | various |
| `GetVariableLengthValue` | 16 | various |
| `DeleteProperty` | 12 | various |

**Test cases to add** *(add to existing `UnicodePropertyContextTests`)*:

| Test name | Verifies |
|---|---|
| `SetFitsInFourBytesValue_4ByteProperty_UpdatesRecord` | Inline update path |
| `SetFitsInFourBytesValue_SizeChanged_ReallocatesRecord` | Size-change branch |
| `SetVariableLengthValue_NewProperty_Allocates` | New heap allocation |
| `SetVariableLengthValue_UpdatedValue_ResizesHeap` | Resize path |
| `GetVariableLengthValue_ExistingProperty_ReturnsBytes` | Read back |
| `DeleteProperty_ExistingProperty_RemovesRecord` | Delete path |

---

### `WriteLaterHeapOnNodePropertyContextStorage` — (partial 22%) `[102 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `GetValue(PCBTHRecord)` (partial 22%) | 74 | many branches |
| `SetValue` | 28 | various |

**Test cases to add** *(add to existing `SingleBlockPropertyContextTests`)*:

| Test name | Verifies |
|---|---|
| `GetValue_FixedSizeProperty_ReturnsByteArray` | Fixed-size branch |
| `GetValue_VariableSizeProperty_ReturnsByteArray` | Variable-size branch |
| `GetValue_MVProperty_ReturnsByteArray` | Multi-value branch |
| `SetValue_FixedSize_UpdatesRecord` | Fixed-size set |
| `SetValue_VariableSize_UpdatesRecord` | Variable-size set |

---

### `WriteLaterHeapOnNodeTableContextStorage` — `[72 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `GetValue`, `SetValue`, `AddRow`, `DeleteRow` | 72 total | all methods |

**Test cases to add** *(suggested class: `WriteLaterHeapOnNodeTableContextStorageTests`)*:

| Test name | Verifies |
|---|---|
| `GetValue_ExistingCell_ReturnsBytes` | Row/column lookup |
| `SetValue_ExistingRow_UpdatesCell` | Update path |
| `AddRow_AddsNewRowWithDefaults` | Row insertion |
| `DeleteRow_RemovesRow` | Row deletion |

---

### `TableContextReaderWriter` — `Pst\LTPLayer\TableContext\TableContextReaderWriter.cs` `[99 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `WriteRow` | 24 | various |
| `ReadRow` | 22 | various |
| `AddColumn` | 18 | various |
| `DeleteRow` | 17 | various |
| `ReadContext` (partial 61%) | 5 | various |

**Test cases to add** *(add to existing `TableContextTests`)*:

| Test name | Verifies |
|---|---|
| `WriteRow_NewRow_CanBeReadBack` | Round-trip |
| `AddColumn_AddsColumnWithDefaultValues` | Column insertion |
| `DeleteRow_ExistingRow_RemovesRow` | Row removal |
| `ReadRow_ReturnsCorrectPropertyValues` | Read path |

---

### `AbstractTableContextRow` — `[81 blk]`

All 9 functions uncovered. **Suggested class:** `AbstractTableContextRowTests`.

| Test name | Verifies |
|---|---|
| `GetProperty_ExistingProp_ReturnsValue` | Property access |
| `SetProperty_UpdatesRow` | Property mutation |
| `HasProperty_ExistingKey_ReturnsTrue` | Presence check |
| `HasProperty_MissingKey_ReturnsFalse` | Absence check |

---

## P7 · PhysicalLayout — `Pst\PhysicalLayout\`

### `AllocationValidator` — `Pst\PhysicalLayout\AllocationValidator.cs` `[partial — 10 fns]`

**Test cases to add** *(add to existing allocation tests)*:

| Test name | Verifies |
|---|---|
| `Validate_ConsistentAllocation_NoErrors` | Happy path |
| `Validate_DoubleAllocatedBlock_ReportsError` | Overlap detection |
| `Validate_UnmappedBlock_ReportsError` | AMap mismatch |

---

### `NdbLayerPstCloner` — `Pst\PhysicalLayout\NdbLayerPstCloner.cs` `[partial — 150+ blk total]`

| Function | Blk | Coverage % |
|---|---|---|
| `Clone(IIntermediateBTPage,…)` | 50 | 1.96% |
| `CloneBtPage(IBTPage,…)` | 24 | 4.00% |
| `CloneBTPages()` | 31 | 36.73% |
| `CloneHeader()` | 18 | 33.33% |

**Test cases to add** *(add to existing `NdbLayerPstClonerTests`)*:

| Test name | Verifies |
|---|---|
| `Clone_IntermediatePageWithChildren_ClonesAllChildren` | Recursive clone |
| `CloneBtPage_LeafPage_CopiesAllEntries` | Leaf-page clone |
| `CloneBtPage_IntermediatePage_ClonesRecursively` | Intermediate-page clone |
| `CloneHeader_UnicodeSource_ProducesValidHeader` | Unicode header clone |
| `CloneHeader_AnsiSource_ProducesValidHeader` | ANSI header clone |
| `CloneBTPages_NBTAndBBT_AreCorrect` | Full BT clone |

---

### `AbstractAMapPage` — `[110 blk across multiple methods]`

| Function | Blk | Coverage % |
|---|---|---|
| `UnallocateUpdateFreeBlockRanges(int)` | 29 | 21.62% |
| `AllocateByteOffset(long,long)` | 8 | 55.56% |
| `IsRelativeByteOffsetFullyAllocated` | 6 | 70.00% |
| Other allocation helpers | 67 | 0% |

**Test cases to add** *(add to existing `UnicodeAMapPageTests` / `AnsiAMapPageTests`)*:

| Test name | Verifies |
|---|---|
| `UnallocateUpdateFreeBlockRanges_Single_MarksBlockFree` | Single-block unalloc |
| `UnallocateUpdateFreeBlockRanges_Multiple_MarksAllFree` | Multi-block unalloc |
| `AllocateByteOffset_ExactFit_ReturnsOffset` | Exact-fit path |
| `AllocateByteOffset_FragmentedFit_UsesFirstAvailable` | Fragmentation path |
| `IsRelativeByteOffsetFullyAllocated_AllocatedRange_ReturnsTrue` | Positive query |
| `IsRelativeByteOffsetFullyAllocated_FreeRange_ReturnsFalse` | Negative query |

---

### `AbstractAllocator` — `[75 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `Write()` (partial 62%) | 15 | 337–348 |
| `Allocate(long)` | 24 | various |
| `Unallocate(long,int)` | 18 | various |
| `AddPage` | 18 | various |

**Test cases to add** *(add to existing `UnicodeAllocatorTests`)*:

| Test name | Verifies |
|---|---|
| `Write_AfterAllocate_PersistsAllocationMap` | Persistence path |
| `Allocate_LargeBlock_SpansMultiplePages` | Multi-page allocation |
| `Unallocate_Block_MarksAMapFree` | Deallocation path |
| `AddPage_ExtendsAllocator` | Page addition |

---

### `CrcValidator` — `Pst\PhysicalLayout\CrcValidator.cs` `[114 blk]`

All uncovered. **Suggested class:** `CrcValidatorTests`.

| Test name | Verifies |
|---|---|
| `Validate_ValidPage_ReturnsTrue` | CRC match |
| `Validate_CorruptedPage_ReturnsFalse` | CRC mismatch |
| `Validate_Header_UsesHeaderCrcOffsets` | Header CRC |

---

### `FolderAssociatedContentsTable` — `[154 blk]`

All 4 functions uncovered. **Suggested class:** `FolderAssociatedContentsTableTests`.

| Test name | Verifies |
|---|---|
| `GetRows_PopulatedTable_ReturnsAllRows` | Row enumeration |
| `AddRow_AddsNewFAIItem` | Insert path |
| `DeleteRow_RemovesFAIItem` | Delete path |
| `GetCount_ReturnsCorrectCount` | Count property |

---

### `CommonHeader.ClientSignatureType` — partial (47%)

| Function | Blk | Uncovered lines |
|---|---|---|
| `get_ClientSignatureType` | 11 | 41–55 |

**Test cases to add** *(add to existing `CommonHeaderValidatorTests`)*:

| Test name | Verifies |
|---|---|
| `ClientSignatureType_OST_ReturnsOST` | OST branch |
| `ClientSignatureType_PST_ReturnsPST` | PST branch |
| `ClientSignatureType_Unknown_ThrowsOrDefault` | Unknown value branch |

---

## P8 · Mapi.API — `Pst\Mapi\API\`

### `EmailMessage` — `Pst\Mapi\API\EmailMessage.cs` `[83 blk, 15 fns]`

All functions 0% covered. **Suggested class:** extend `EmailMessageTests`.

| Test name | Verifies |
|---|---|
| `Subject_Get_ReturnsStoredValue` | Property read |
| `Subject_Set_UpdatesStore` | Property write |
| `Body_Get_ReturnsStoredValue` | Body text read |
| `Body_Set_UpdatesStore` | Body text write |
| `Sender_Get_ReturnsRecipient` | Sender property |
| `Recipients_Get_ReturnsRecipientList` | Recipient list |
| `Attachments_Get_ReturnsAttachmentList` | Attachment list |
| `MessageFlags_Get_ReturnsFlags` | Flags property |

---

### `Contact` — `Pst\Mapi\API\Contact.cs` `[82 blk, 9 fns]`

All uncovered. **Suggested class:** extend `ContactTests`.

| Test name | Verifies |
|---|---|
| `FullName_Get_ReturnsStoredValue` | Name field |
| `Email_Get_ReturnsStoredValue` | Email field |
| `HomeAddress_Get_ReturnsAddress` | Address sub-object |
| `WorkAddress_Get_ReturnsAddress` | Work address |
| `OtherAddress_Get_ReturnsAddress` | Other address |

---

### `Message` — `Pst\Mapi\API\Message.cs` `[65 blk, 19 fns]`

All uncovered. **Suggested class:** extend `MessageTests`.

| Test name | Verifies |
|---|---|
| `Subject_Get/Set_RoundTrip` | String property |
| `Sensitivity_Get/Set_RoundTrip` | Enum property |
| `Importance_Get/Set_RoundTrip` | Enum property |
| `MessageClass_Get/Set_RoundTrip` | Class string |
| `CreationTime_Get/Set_RoundTrip` | DateTime property |
| `LastModificationTime_Get/Set_RoundTrip` | DateTime property |

---

### `BodyFormat` — `Pst\Mapi\API\Messages\BodyFormat.cs` `[74 blk, 10 fns]`

`SetNativeBodyValue` is partial (50%). All others 0%.

| Test name | Verifies |
|---|---|
| `SetNativeBodyValue_Html_SetsHtmlFlag` | HTML branch |
| `SetNativeBodyValue_RtfCompressed_SetsRtfFlag` | RTF branch |
| `SetNativeBodyValue_PlainText_SetsPlainFlag` | Plain text branch |
| `SetNativeBodyValue_NullBody_ClearsFlag` | Null branch |
| `GetNativeBodyType_AfterSet_ReturnsExpectedType` | Round-trip |

---

### `UIntDateTimeListAdapter` — `[61 blk, 14 fns]`

All uncovered. **Suggested class:** `UIntDateTimeListAdapterTests`.

| Test name | Verifies |
|---|---|
| `Add_DateTime_ConvertsToUInt` | UTC-to-uint conversion |
| `Get_Index_ConvertsBackToDateTime` | uint-to-DateTime conversion |
| `Count_ReturnsItemCount` | Count property |
| `RoundTrip_AddThenGet_PreservesValue` | Add → get |

---

### `Meeting` — `Pst\Mapi\API\Meeting.cs` `[4 blk]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `get_Subject` | 2 | varies |
| `get_Organizer` | 2 | varies |

**Test cases to add** *(add to existing meeting tests)*:

| Test name | Verifies |
|---|---|
| `Subject_Get_ReturnsStoredValue` | String property |
| `Organizer_Get_ReturnsRecipient` | Organizer field |

---

## P9 · MessagingLayer — `Pst\MessagingLayer\`

### `RecipientTableContextRow` — `[100 blk, 39 fns]`

All 39 functions are 0% covered. **Suggested class:** extend `RecipientTableTests`.

| Test name | Verifies |
|---|---|
| `DisplayName_Get_ReturnsValue` | String property |
| `EmailAddress_Get_ReturnsValue` | Email property |
| `RecipientType_Get_ReturnsValue` | Enum property |
| `AddressType_Get_ReturnsValue` | SMTP/EX address type |

---

### `PstRecipientList` — `Pst\MessagingLayer\PstRecipientList.cs` `[103 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `GetEnumerator()` | 18 | various |
| `Add(IMapiRecipient)` | 12 | various |
| `Remove(IMapiRecipient)` | 10 | various |
| `GetByEmailAddress(string)` | 12 | various |
| `GetByDisplayName(string)` | 12 | various |

**Test cases to add** *(add to existing `RecipientTests`)*:

| Test name | Verifies |
|---|---|
| `Add_NewRecipient_IncreasesCount` | Insert |
| `Remove_ExistingRecipient_DecreasesCount` | Delete |
| `GetByEmailAddress_Match_ReturnsRecipient` | Lookup hit |
| `GetByEmailAddress_NoMatch_ReturnsNull` | Lookup miss |
| `GetEnumerator_ReturnsAllRecipients` | Iteration |

---

### `PstNodeAttachmentList` — `[75 blk]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `Add(IMapiAttachment)` | 14 | various |
| `Remove(IMapiAttachment)` | 10 | various |
| `GetByLongFileName(string)` | 12 | various |
| `GetByNumber(int)` | 10 | various |

**Test cases to add** *(add to existing `PstNodeAttachmentListTests`)*:

| Test name | Verifies |
|---|---|
| `Add_NewAttachment_IncreaseCount` | Insert |
| `Remove_ExistingAttachment_DecreasesCount` | Delete |
| `GetByLongFileName_ExistingFile_ReturnsAttachment` | Filename lookup |
| `GetByNumber_ValidIndex_ReturnsAttachment` | Index lookup |

---

### `OutgoingQueueTableContextRow` — `[51 blk, 19 fns]`

All uncovered. **Suggested class:** `OutgoingQueueTableContextRowTests`.

| Test name | Verifies |
|---|---|
| `MessageId_Get_ReturnsValue` | Entry ID field |
| `RetryTime_Get_ReturnsValue` | Retry timestamp |
| `RoundTrip_SerializeDeserialize` | Write then read |

---

### `AttachmentTableContextRow` — `[11 fns, all 0%]`

**Test cases to add** *(add to existing `AttachmentTableTests`)*:

| Test name | Verifies |
|---|---|
| `LongFileName_Get_ReturnsValue` | Long filename property |
| `AttachMethod_Get_ReturnsValue` | Attach method enum |
| `AttachNumber_Get_ReturnsValue` | Attachment number |

---

## P10 · Folders — `Pst\Folders\`

### `FolderHierarchy` — `Pst\Folders\FolderHierarchy.cs` `[88 blk, 5 fns]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `CreateChild(string,FolderType)` | 28 | various |
| `Delete(NodeID)` | 22 | various |
| `Rename(NodeID,string)` | 16 | various |
| `Move(NodeID,NodeID)` | 14 | various |
| `GetChildren(NodeID)` | 8 | various |

**Test cases to add** *(add to existing `FolderHierarchyTests`)*:

| Test name | Verifies |
|---|---|
| `CreateChild_ValidParent_CreatesSubfolder` | Folder creation |
| `CreateChild_DuplicateName_ThrowsOrSucceeds` | Name collision path |
| `Delete_ExistingFolder_RemovesFromHierarchy` | Delete path |
| `Rename_ExistingFolder_UpdatesName` | Rename path |
| `Move_ToNewParent_UpdatesParentId` | Move path |
| `GetChildren_WithSubfolders_ReturnsAll` | Children enumeration |

---

### `CompositeFolder` — `[102 blk, 15 fns]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `GetMessages()` | 18 | various |
| `GetAssociatedContents()` | 16 | various |
| `MoveMessage(NodeID, NodeID)` | 14 | various |
| `DeleteMessage(NodeID)` | 12 | various |
| `CopyMessage(NodeID, NodeID)` | 12 | various |

**Test cases to add** *(add to existing `CompositeFolderTests`)*:

| Test name | Verifies |
|---|---|
| `GetMessages_NonEmptyFolder_ReturnsAllMessages` | Message enumeration |
| `GetAssociatedContents_ReturnsFAIItems` | FAI enumeration |
| `MoveMessage_ValidMessage_MovesToTarget` | Move path |
| `DeleteMessage_ExistingMessage_RemovesFromFolder` | Delete path |
| `CopyMessage_ValidMessage_AppearInTargetFolder` | Copy path |

---

### `FolderHierarchyTable` — `[53 blk, 1 fn]`

| Function | Blk | Key uncovered lines |
|---|---|---|
| `GetFolderHierarchyTableRows()` | 53 | many lines |

**Test cases to add** *(add to existing `FolderHierarchyTests`)*:

| Test name | Verifies |
|---|---|
| `GetFolderHierarchyTableRows_PopulatedHierarchy_ReturnsAllRows` | All rows returned |

---

### `FolderContentsTableContextRow` — `[131 blk, 52 fns]`

All 52 functions uncovered. **Suggested class:** `FolderContentsTableContextRowTests`.

| Test name | Verifies |
|---|---|
| `Subject_Get_ReturnsValue` | Subject field |
| `SenderName_Get_ReturnsValue` | Sender field |
| `MessageDeliveryTime_Get_ReturnsValue` | Date field |
| `MessageSize_Get_ReturnsValue` | Size field |
| `MessageFlags_Get_ReturnsFlags` | Flag bits |

---

### `FolderAssociatedContentsTableContextRow` — `[72 blk, 29 fns]`

All uncovered. **Suggested class:** `FolderAssociatedContentsTableContextRowTests`.

| Test name | Verifies |
|---|---|
| `MessageClass_Get_ReturnsValue` | FAI class |
| `Subject_Get_ReturnsValue` | FAI subject |

---

### `SearchFolderContentsTableContextRow` — `[88 blk, 35 fns]`

All uncovered. **Suggested class:** `SearchFolderContentsTableContextRowTests`.

| Test name | Verifies |
|---|---|
| `SearchFolderNid_Get_ReturnsValue` | NID field |
| `SearchKey_Get_ReturnsBytes` | Key field |

---

### `FolderAssociatedContentsTable` — `[154 blk, 4 fns]`

All uncovered. *(Also listed under PhysicalLayout above for same type.)*  
**Suggested class:** `FolderAssociatedContentsTableTests`.

---

## P11 · Mapi Core — `Pst\Mapi\`

> **Note:** The majority of the project's gap (≈ 5,900 uncovered blocks) lives here.  
> All the high-level Mapi wrapper types are 0% covered — no test exercises them directly.  
> These types are facades over `AbstractPropertyContextMapiPropertyReaderWriter` which has  
> some coverage; extending those existing tests is the fastest path to coverage.

### Coverage by type

| Type | Uncovered blk | Fns | File |
|---|---|---|---|
| `MapiContact` | ~500 | 201 | `MapiContact.cs` |
| `MapiEmailMessage` | ~450 | 156 | `MapiEmailMessage.cs` |
| `MapiAddressBook` | ~420 | 149 | `MapiAddressBook.cs` |
| `MapiMessage` | ~380 | 128 | `MapiMessage.cs` |
| `AbstractMapiPropertyReaderWriter` | ~320 | 113 | abstract base |
| `AbstractMapiItem` | ~250 | 84 | abstract base |
| `MapiAppointment` | ~220 | 79 | `MapiAppointment.cs` |
| `MapiTask` | ~148 | 48 | `MapiTask.cs` |
| `AbstractReadOnlyMapiItem` | ~137 | 44 | abstract base |
| `MapiAttachment` | ~100 | 40 | `MapiAttachment.cs` |
| `MapiMeeting` | ~82 | 33 | `MapiMeeting.cs` |
| `MapiRecipient` | ~77 | 30 | `MapiRecipient.cs` |
| `MapiDelegateInformation` | ~75 | 30 | `MapiDelegateInformation.cs` |
| `MapiRss` | ~65 | 26 | `MapiRss.cs` |
| `MapiFolder` | ~65 | 26 | `MapiFolder.cs` |
| `MapiMeetingRequest` | ~52 | 21 | `MapiMeetingRequest.cs` |
| `MapiMeetingResponse` | ~46 | 17 | `MapiMeetingResponse.cs` |
| `MapiReminder` | ~40 | 11 | `MapiReminder.cs` |
| `MapiMeetingCancellation` | ~38 | 13 | `MapiMeetingCancellation.cs` |
| `MapiExceptionEmbeddedMessage` | ~36 | 14 | `MapiExceptionEmbeddedMessage.cs` |
| `MapiExceptionAttachment` | ~36 | 14 | `MapiExceptionAttachment.cs` |
| `MapiJournal` | ~30 | 10 | `MapiJournal.cs` |

**Strategy:** Each Mapi type exposes MAPI properties as .NET properties backed by  
`IMapiPropertyReader`/`IMapiPropertyWriter`. The recommended approach is:

1. Use the existing `AbstractPropertyContextMapiPropertyReaderWriterTests` stub pattern.
2. For each type create a test class `Mapi<TypeName>Tests` with a mock/stub reader-writer.
3. Test each property's get/set path with at least one round-trip test.

**Minimum test cases per type** (repeat for all types above):

| Test name pattern | Verifies |
|---|---|
| `<Property>_Get_WhenPropertySet_ReturnsExpectedValue` | Read path |
| `<Property>_Set_StoresValueInWriter` | Write path |
| `<Property>_Get_WhenPropertyMissing_ReturnsDefault` | Missing property default |

**Priority sub-list:**

- `MapiContact` — `FirstName`, `LastName`, `EmailAddress`, `HomePhoneNumber`, `BusinessPhoneNumber`, `HomeAddress`, `WorkAddress`
- `MapiEmailMessage` — `Subject`, `Body`, `HtmlBody`, `RtfBody`, `SenderName`, `SenderEmailAddress`, `ToRecipients`, `CcRecipients`
- `MapiMessage` — `MessageClass`, `Subject`, `CreationTime`, `LastModificationTime`, `Flags`
- `MapiAppointment` — `Start`, `End`, `Location`, `BusyStatus`, `RecurrencePattern`
- `MapiTask` — `Subject`, `StartDate`, `DueDate`, `PercentComplete`, `TaskStatus`
- `MapiAttachment` — `LongFileName`, `AttachMethod`, `AttachData`, `MimeType`

---

### `ReflectionPropertyDefinitions` — `Pst\Mapi\Property\ReflectionPropertyDefinitions.cs` `[146 blk]`

All 5 functions uncovered (0%). **Suggested class:** `ReflectionPropertyDefinitionsTests`.

| Test name | Verifies |
|---|---|
| `GetPropertyDefinition_KnownTag_ReturnsDefinition` | Reflection lookup hit |
| `GetPropertyDefinition_UnknownTag_ReturnsNull` | Lookup miss |
| `GetAllDefinitions_ReturnsPopulatedDictionary` | Bulk reflection load |

---

### `PropertyDefinitionComparer` — `[67 blk, 1 fn]`

`Compare(PropertyDefinition, PropertyDefinition)` is 0% covered.

| Test name | Verifies |
|---|---|
| `Compare_LessThan_ReturnsNegative` | Ordering |
| `Compare_Equal_ReturnsZero` | Equality |
| `Compare_GreaterThan_ReturnsPositive` | Reverse ordering |

---

### `PropertyDefinitionEqualityComparer` — `[101 blk, 3 fns]`

| Test name | Verifies |
|---|---|
| `Equals_SameDefinition_ReturnsTrue` | Equality by Id+Type |
| `Equals_DifferentType_ReturnsFalse` | Mismatch |
| `GetHashCode_SameDefinition_SameHash` | Hash consistency |

---

### `PropertyDefinitionIdTypeEqualityComparer` — `[62 blk, 2 fns]`

| Test name | Verifies |
|---|---|
| `Equals_SameIdAndType_ReturnsTrue` | Id+Type equality |
| `GetHashCode_SameIdType_SameHash` | Hash consistency |

---

### `Mapi.Structures` — `RecipientFlags`, `SystemTime`, `RecipientRow`

#### `RecipientFlags` `[70 blk, 20 fns]`

All uncovered. **Suggested class:** extend `RecipientFlagsTests`.

| Test name | Verifies |
|---|---|
| `Read_KnownBytes_PopulatesAllFlags` | Deserialization |
| `Write_PopulatedFlags_ProducesCorrectBytes` | Serialization |
| `RoundTrip_PreservesAllFlags` | Symmetry |

---

#### `SystemTime` `[69 blk, 9 fns]`

All uncovered. **Suggested class:** `SystemTimeTests`.

| Test name | Verifies |
|---|---|
| `Read_KnownBytes_ReturnsCorrectFields` | Deserialization (year/month/day etc.) |
| `Write_KnownFields_ProducesCorrectBytes` | Serialization |
| `ToDateTime_ConvertsCorrectly` | DateTime conversion |
| `FromDateTime_ConvertsCorrectly` | DateTime → SystemTime |
| `RoundTrip_PreservesDateTime` | Symmetry |

---

#### `RecipientRow` `[112 blk]` — partial (42% covered)

| Function | Blk | Uncovered lines |
|---|---|---|
| `Read(BinaryReader)` | 55 | complex conditional branches |
| `Write(BinaryWriter)` | 32 | various |
| `Read(RecipientFlags,…)` | 25 | various |

**Test cases to add** *(add to existing `RecipientTableTests`)*:

| Test name | Verifies |
|---|---|
| `Read_ExchangeAddressType_DeserializesCorrectly` | EX address type branch |
| `Read_OneOffAddressType_DeserializesCorrectly` | One-off address type branch |
| `Read_PDLAddressType_DeserializesCorrectly` | Personal distribution list branch |
| `Write_ExchangeRecipient_ProducesCorrectBytes` | EX serialization |
| `RoundTrip_AllAddressTypes_PreserveData` | Full round-trip per type |

---

### `OXOCAL` structures

#### `ExceptionInfo` `[81 blk, 2 fns]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `Read(BinaryReader)` | 51 | all branches of exception reading |
| `Write(BinaryWriter)` | 30 | various |

| Test name | Verifies |
|---|---|
| `Read_WithSubjectOverride_ParsesSubject` | OverrideFlags.Subject branch |
| `Read_WithLocationOverride_ParsesLocation` | Location branch |
| `Read_WithNoOverrides_ParsesMinimalException` | Minimal exception |
| `Write_WithAllOverrides_ProducesCorrectBytes` | Full serialization |
| `RoundTrip_AllOverrideFlags_PreserveData` | Symmetry |

---

#### `RecurrencePatternStructure` `[79 blk, 4 fns]`

| Test name | Verifies |
|---|---|
| `Read_DailyPattern_ParsesCorrectly` | PatternType=Day |
| `Read_WeeklyPattern_ParsesCorrectly` | PatternType=Week |
| `Read_MonthlyPattern_ParsesCorrectly` | PatternType=Month |
| `Read_NthOccurrence_ParsesCorrectly` | End type = NthOccurrence |
| `Write_RoundTrip_PreservesAllFields` | Serialization symmetry |

---

#### `AppointmentRecurrencePattern` `[71 blk, 4 fns]`

| Test name | Verifies |
|---|---|
| `Read_WithExceptions_ParsesAllExceptions` | Exception array |
| `Read_WithExtendedExceptions_ParsesAll` | Extended exception array |
| `Write_WithExceptions_ProducesCorrectBytes` | Exception serialization |
| `RoundTrip_ComplexPattern_PreservesData` | Full round-trip |

---

#### `PatternTypeSpecificWeek` `[68 blk, 18 fns]`

All uncovered. **Suggested class:** `PatternTypeSpecificWeekTests`.

| Test name | Verifies |
|---|---|
| `Read_KnownBytes_ParsesToDayOfWeekMask` | Deserialization |
| `Write_KnownMask_ProducesCorrectBytes` | Serialization |
| `DayOfWeekMask_AllDays_ReturnsCorrectValue` | Bitmask helper |

---

## P12 · Tnef — `Pst\Tnef\`

> All TNEF attribute types are 0% covered. The existing `TnefMessage` is also heavily uncovered.  
> **Suggested test class:** one class per attribute type, or a single parameterized class  
> `TnefAttributeTests` covering the factory + all concrete types.

### `TnefMessage` — `[150 blk, 5 fns]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `Read(Stream)` | 78 | 25–160 |
| `GetMessages()` | 38 | 168–230 |
| `GetAttachments()` | 24 | 235–290 |

| Test name | Verifies |
|---|---|
| `Read_ValidTnefStream_ParsesAllAttributes` | Happy path |
| `Read_InvalidMagicNumber_Throws` | Format error |
| `GetMessages_AfterRead_ReturnsAllMessages` | Message extraction |
| `GetAttachments_AfterRead_ReturnsAllAttachments` | Attachment extraction |
| `GetAttachments_NoAttachments_ReturnsEmpty` | Empty attachment list |

---

### `AbstractTnefAttribute` `[6 blk]`

| Test name | Verifies |
|---|---|
| `Constructor_NoArgs_SetsDefaults` | Default constructor |
| `Constructor_LevelData_SetsProperties` | Parameterised constructor |

---

### Per-attribute type (apply pattern to all below)

For each of: `AttachCreateDateAttribute`, `AttachDataAttribute`, `AttachModifyDateAttribute`,  
`AttachRendDataAttribute`, `AttachTitleAttribute`, `BodyAttribute`, `DateEndAttribute`,  
`DateModifiedAttribute`, `DateRecdAttribute`, `DateSentAttribute`, `DateStartAttribute`,  
`FromAttribute`, `IntegerAttribute`, `MessageStatusAttribute`, `OemCodepageAttribute`,  
`TextAttribute`, `TnefDateAttribute`, `TnefVersionAttribute`:

| Test name pattern | Verifies |
|---|---|
| `Constructor_NoArgs_SetsDefaultTypeAndLevel` | Default constructor |
| `Constructor_LevelAndData_SetsProperties` | Data constructor |
| `ReadDataAndChecksum_ValidData_PopulatesValue` | `ReadDataAndChecksum` |
| `ReadValue_ValidData_ReturnsExpectedValue` | `ReadValue` (where applicable) |

---

## P13 · NamePropertyLookup — `Pst\NamePropertyLookup\`

### `PstNamePropertyLookupMap` — `[6 blk]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `OnNumericEntryStreamEntryWritten(NAMEID)` | 3 | 82–84 |
| `OnStringEntryRead(NAMEID, string)` | 3 | 96 |

**Test cases to add** *(add to existing `UnicodePstNamePropertyLookupMapTests`)*:

| Test name | Verifies |
|---|---|
| `OnNumericEntryStreamEntryWritten_ValidNameId_StoresEntry` | Write callback |
| `OnStringEntryRead_ValidString_StoresStringEntry` | Read callback |

---

### `AbstractPropertyContextNamePropertyLookupMap` — `[2 blk]`

| Function | Blk | Uncovered lines |
|---|---|---|
| `ReadHashTable()` | 2 | 81–83 |

**Test cases to add** *(add to existing `AbstractNamePropertyLookupMapTests`)*:

| Test name | Verifies |
|---|---|
| `ReadHashTable_PopulatedContext_ReturnsHashTable` | Hash table read path |

---

## 3 · Quick-Win Matrix

The table below orders work by **ROI** (uncovered blocks per test case effort).

| Rank | Type / File | Blk gap | Est. test cases | Blk/test |
|---|---|---|---|---|
| 1 | `HexConversion` | 119 | 8 | 14.9 |
| 2 | `BoundStream` | 114 | 11 | 10.4 |
| 3 | `ChainedStream` | 114 | 8 | 14.3 |
| 4 | `CrcValidator` | 114 | 3 | 38.0 |
| 5 | `FolderAssociatedContentsTable` | 154 | 4 | 38.5 |
| 6 | `AllocationValidator` | ~160 | 3 | 53.3 |
| 7 | `BitHelper` | ~200 | 5 | 40.0 |
| 8 | `BitManipulation` | 62 | 3 | 20.7 |
| 9 | `PropertyDefinitionComparer` | 67 | 3 | 22.3 |
| 10 | `BTreeOnHeapReaderWriter` | 63 | 7 | 9.0 |
| 11 | `BitArrayExtensions` | 63 | 3 | 21.0 |
| 12 | `BinaryReaderExtensions` | 63 | 4 | 15.8 |
| 13 | `CLZF` | 59 | 4 | 14.8 |
| 14 | `TreeNode<T>` / `Tree<T>` | 57+12 | 5 | 13.8 |
| 15 | `RecurrencePatternStructure` | 79 | 5 | 15.8 |
| 16 | `ExceptionInfo` | 81 | 5 | 16.2 |
| 17 | `SystemTime` | 69 | 5 | 13.8 |
| 18 | `PstEntryId` | 15 | 8 | 1.9 |

---

## 4 · Suggested Implementation Order

```
Sprint 1 — Low-risk, high-impact utilities
  P4  HexConversion, BoundStream, ChainedStream, BinaryReader/WriterExtensions
  P4  BitHelper, BitManipulation, BitArrayExtensions, BitInfo
  P4  Crc32 (extend existing), ArrayExtensions, IEnumerableExtensions
  P4  Md5Hasher, ResourceHelper, TreeNode/Tree, DateTimeConvert, IntRange
  P1  PstEntryId (all 8 test cases)
  P3  DecodingStream (extend existing), CompressibleEncoder, CLZF, PermutativeEncoding

Sprint 2 — NDB/LTP infrastructure
  P5  BtPagesManager (extend existing), AbstractNodeDatabase, NodeDatabaseValidator
  P6  HeapOnNodeBlock, BTreeOnHeapReaderWriter, PropertyContextReaderWriter
  P6  WriteLaterPropertyContextStorage, WriteLaterTableContextStorage
  P6  AbstractHeapOnNodeReaderWriter, HeapOnNodeReaderWriter, IndexBTHRecordCollection

Sprint 3 — PhysicalLayout
  P7  AllocationValidator, CrcValidator, AbstractAMapPage, AbstractAllocator
  P7  NdbLayerPstCloner, FolderAssociatedContentsTable, CommonHeader
  P2  MessageStore, MessageStoreValidator, PstAttachmentList, PstContact

Sprint 4 — Mapi.API + MessagingLayer
  P8  EmailMessage, Contact, Message, BodyFormat, UIntDateTimeListAdapter, Meeting
  P9  RecipientTableContextRow, PstRecipientList, PstNodeAttachmentList
  P9  OutgoingQueueTableContextRow, AttachmentTableContextRow

Sprint 5 — Folders
  P10 FolderHierarchy, CompositeFolder, FolderHierarchyTable
  P10 FolderContentsTableContextRow, FolderAssociatedContentsTableContextRow
  P10 SearchFolderContentsTableContextRow

Sprint 6 — Mapi Structures (serialization)
  P11 RecipientFlags, SystemTime, RecipientRow
  P11 ExceptionInfo, RecurrencePatternStructure, AppointmentRecurrencePattern
  P11 PatternTypeSpecificWeek, PropertyDefinitionComparer, PropertyDefinitionEqualityComparer

Sprint 7 — Tnef
  P12 TnefMessage + all concrete attribute types

Sprint 8 — Mapi Core (largest body of work)
  P11 MapiContact, MapiEmailMessage, MapiAddressBook (one type per task)
  P11 MapiMessage, MapiAppointment, MapiTask, MapiAttachment
  P11 MapiMeeting, MapiRecipient, MapiDelegateInformation
  P11 MapiRss, MapiFolder, remaining Mapi types
  P11 ReflectionPropertyDefinitions, PropertyDefinitions

Sprint 9 — NamePropertyLookup
  P13 PstNamePropertyLookupMap, AbstractPropertyContextNamePropertyLookupMap
```

---

*Document generated from binary coverage file `tamas_DRITWKS01_2026-03-23.16_40_55.coverage`  
converted via `dotnet-coverage merge -f xml`.*
