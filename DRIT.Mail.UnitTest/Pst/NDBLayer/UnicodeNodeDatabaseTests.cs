namespace DRIT.Mail.Pst.UnitTest.NDBLayer
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.Blocks;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.IO;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeNodeDatabaseTests
    {
        
        [TestMethod]
        public void AllocateBlockId()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                Assert.AreEqual(0x8, file.NodeDatabase.AddNodeWithData(NidType.NID_TYPE_INTERNAL,new byte[]{1,2}).BlockIdValue);
                Assert.AreEqual(0xC, file.NodeDatabase.AddNodeWithData(NidType.NID_TYPE_INTERNAL, new byte[] { 2, 3 }).BlockIdValue);
                Assert.AreEqual(0x10, file.NodeDatabase.AddNodeWithData(NidType.NID_TYPE_INTERNAL, new byte[] { 3, 4 }).BlockIdValue);
            }
        }

        [TestMethod]
        public void AllocateNodeId()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                Assert.AreEqual(0x8021U, file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL).NbtEntry.Nid.Value);
                Assert.AreEqual(0x8041U, file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL).NbtEntry.Nid.Value);
                Assert.AreEqual(0x8022U, file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_FOLDER).NbtEntry.Nid.Value);
            }
        }

        

        [TestMethod]
        public void AddNodeWithData_NidType_GetBlockData()
        {
            var value = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
            using (var stream = new MemoryStream())
            {
                using (var valueStream = new MemoryStream(value))
                {
                    var file = PstFile.CreateBlank(stream);

                    var node = file.NodeDatabase.AddNodeWithData(NidType.NID_TYPE_INTERNAL, valueStream, valueStream.Length);
                    Assert.IsNotNull(node.Block);
                    var actualValue1 = file.NodeDatabase.GetBlockData(node);
                    CollectionAssert.AreEqual(value, actualValue1);
                }
                
            }
        }

        [TestMethod]
        public void GetDataBlockBids_XBlock_YieldsAllDataBids()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                file.NodeDatabase.SetNodeData(node, this.CreateXBlockSizeSampleData());

                var dataBids = file.NodeDatabase.GetDataBlockBids(node.BlockIdValue).ToArray();

                Assert.AreEqual(2, dataBids.Length);
                foreach (var dataBid in dataBids)
                {
                    Assert.IsTrue(file.NodeDatabase.GetBlockEntryByBID(dataBid).IsFound);
                    Assert.IsFalse(file.NodeDatabase.CreateBlockId(dataBid).IsInternal);
                }
            }
        }

        [TestMethod]
        public void GetDataBlockBids_MissingBlock_YieldsNothing()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                var dataBids = file.NodeDatabase.GetDataBlockBids(0xABCDEF).ToArray();

                Assert.AreEqual(0, dataBids.Length);
            }
        }

        [TestMethod]
        public void SetNodeData_MultipleStreams_WritesAllData()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var part1 = new byte[] { 1, 2, 3, 4 };
                var part2 = new byte[] { 5, 6, 7, 8, 9 };

                using (var part1Stream = new MemoryStream(part1))
                using (var part2Stream = new MemoryStream(part2))
                {
                    file.NodeDatabase.SetNodeData(node, new[] { part1Stream, part2Stream });
                }

                var blockData = file.NodeDatabase.GetBlockData(node);

                CollectionAssert.AreEqual(part1, blockData.Take(part1.Length).ToArray());

                var part2Found = false;
                for (int i = 0; i <= blockData.Length - part2.Length; i++)
                {
                    if (blockData.Skip(i).Take(part2.Length).SequenceEqual(part2))
                    {
                        part2Found = true;
                        break;
                    }
                }

                Assert.IsTrue(part2Found, "Second stream data should be present in the stored node payload.");
            }
        }

        /// <summary>
        ///     This way it will be assumed that the Block is an XXBlock because btype is 0x01 and cLeves is 2. 
        /// </summary>
        [TestMethod]
        [Ignore]
        public void WriteBlockData_with_1_and_2_as_first_block_data()
        {
            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     The value matters because in ascending order it will be assumed that it is an XXBlock.
        /// </remarks>
        [TestMethod]
        public void AddNodeAndSubNodeWithData_One_Level_Different_Data()
        {
            Node expectedNode;

            var value1 = new byte[] { 8, 7, 6, 5, 4, 3, 2, 1 };
            var value2 = new byte[] { 8, 7, 6, 5, 4, 3, 2 };
            var value3 = new byte[] { 8, 7, 6, 5, 4, 3 };
            var value4 = new byte[] { 8, 7, 6, 5, 4 };
            var value5 = new byte[] { 8, 7, 6, 5 };
            var subNodeDataArguments = new NodeCreationArguments();
            subNodeDataArguments.NidTypeDataPairs.Add(new NidTypeDataPair(NidType.NID_TYPE_ATTACHMENT_TABLE, value1));
            subNodeDataArguments.NidTypeDataPairs.Add(new NidTypeDataPair(NidType.NID_TYPE_RECIPIENT_TABLE, value2));
            subNodeDataArguments.NidTypeDataPairs.Add(new NidTypeDataPair(NidType.NID_TYPE_LTP, value3));
            subNodeDataArguments.NidTypeDataPairs.Add(new NidTypeDataPair(NidType.NID_TYPE_LTP, value4));
            using (var stream = new MemoryStream())
            {

                var file = PstFile.CreateBlank(stream);

                using (var valueStream = new MemoryStream(value5))
                {
                    expectedNode = file.NodeDatabase.AddNodeAndSubnodesWithData(NidType.NID_TYPE_INTERNAL, valueStream, valueStream.Length, subNodeDataArguments);
                    Assert.AreEqual(4,expectedNode.SubNodes.Count);

                    Assert.IsTrue(expectedNode.SubNodes.ContainsKey((uint)SpecialInternalNid.NID_ATTACHMENT_TABLE));
                    Assert.IsTrue(expectedNode.SubNodes.ContainsKey((uint)SpecialInternalNid.NID_RECIPIENT_TABLE));
                    Assert.IsTrue(expectedNode.SubNodes.ContainsKey(0x803F));
                    Assert.IsTrue(expectedNode.SubNodes.ContainsKey(0x805F));

                    var subNodeNids = file.NodeDatabase.GetSubNodeNids(expectedNode.NbtEntry.Nid).ToArray();
                    Assert.AreEqual(4, subNodeNids.Length);

                    var subNodeBidsByType = file.NodeDatabase.GetSubNodeBidsByType(
                        expectedNode.NbtEntry.Nid,
                        NidType.NID_TYPE_LTP).ToArray();
                    Assert.AreEqual(2,subNodeBidsByType.Length);
                }

                var actualNode = file.NodeDatabase.GetNode(expectedNode.NbtEntry.Nid);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     The value matters because in ascending order it will be assumed that it is an XXBlock.
        /// </remarks>
        [TestMethod]
        public void AddNodeAndSubNodeWithData_One_Level_Same_Data()
        {
            Node expectedNode;

            var value = new byte[] { 8, 7, 6, 5, 4, 3, 2, 1 };
            
            var subNodeDataArguments = new NodeCreationArguments();
            subNodeDataArguments.NidTypeDataPairs.Add(new NidTypeDataPair(NidType.NID_TYPE_ATTACHMENT_TABLE, value));
            subNodeDataArguments.NidTypeDataPairs.Add(new NidTypeDataPair(NidType.NID_TYPE_RECIPIENT_TABLE, value));
            subNodeDataArguments.NidTypeDataPairs.Add(new NidTypeDataPair(NidType.NID_TYPE_LTP, value));
            subNodeDataArguments.NidTypeDataPairs.Add(new NidTypeDataPair(NidType.NID_TYPE_LTP, value));
            using (var stream = new MemoryStream())
            {

                var file = PstFile.CreateBlank(stream);

                using (var valueStream = new MemoryStream(value))
                {
                    expectedNode = file.NodeDatabase.AddNodeAndSubnodesWithData(NidType.NID_TYPE_INTERNAL, valueStream, valueStream.Length, subNodeDataArguments);
                    Assert.AreEqual(4, expectedNode.SubNodes.Count);

                    Assert.IsTrue(expectedNode.SubNodes.ContainsKey((uint)SpecialInternalNid.NID_ATTACHMENT_TABLE));
                    Assert.IsTrue(expectedNode.SubNodes.ContainsKey((uint)SpecialInternalNid.NID_RECIPIENT_TABLE));
                    Assert.IsTrue(expectedNode.SubNodes.ContainsKey(0x803F));
                    Assert.IsTrue(expectedNode.SubNodes.ContainsKey(0x805F));

                    var subNodeNids = file.NodeDatabase.GetSubNodeNids(expectedNode.NbtEntry.Nid).ToArray();
                    Assert.AreEqual(4, subNodeNids.Length);

                    var subNodeBidsByType = file.NodeDatabase.GetSubNodeBidsByType(
                        expectedNode.NbtEntry.Nid,
                        NidType.NID_TYPE_LTP).ToArray();
                    Assert.AreEqual(2, subNodeBidsByType.Length);
                }

                var actualNode = file.NodeDatabase.GetNode(expectedNode.NbtEntry.Nid);
            }
        }

        [TestMethod]
        public void AddNodeAndSubNodesInMultipleSteps()
        {
            var valueMessage = new byte[] { 8, 7, 6, 5, 4, 3, 2, 1 };
            var valueAttachmentTable = new byte[] { 1,2,3,4,5 };
            var valueLtp1 = new byte[] {1, 2};
            var valueLtp2 = new byte[] { 2, 3 };
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                var node = file.NodeDatabase.AddNodeWithData(NidType.NID_TYPE_NORMAL_MESSAGE, valueMessage);
                var attachmentTableNodeCreationArguments = new NodeCreationArguments();
                attachmentTableNodeCreationArguments.NidTypeDataPairs.Add(new NidTypeDataPair(NidType.NID_TYPE_ATTACHMENT_TABLE, valueAttachmentTable));
                file.NodeDatabase.AddSubnodesToNode(node, attachmentTableNodeCreationArguments);

                var ltp1NodeCreationArguments = new NodeCreationArguments();
                ltp1NodeCreationArguments.NidTypeDataPairs.Add(new NidTypeDataPair(NidType.NID_TYPE_LTP, valueLtp1));
                file.NodeDatabase.AddSubnodesToNode(node, ltp1NodeCreationArguments);

                var ltp2NodeCreationArguments = new NodeCreationArguments();
                ltp2NodeCreationArguments.NidTypeDataPairs.Add(new NidTypeDataPair(NidType.NID_TYPE_LTP, valueLtp2));
                file.NodeDatabase.AddSubnodesToNode(node, ltp2NodeCreationArguments);

                Assert.AreEqual(3, node.SubNodes.Count);

                Assert.IsTrue(node.SubNodes.ContainsKey((uint)SpecialInternalNid.NID_ATTACHMENT_TABLE));

                Assert.IsTrue(node.SubNodes[(uint)SpecialInternalNid.NID_ATTACHMENT_TABLE].BlockIdValue != 0);
                Assert.IsTrue(node.SubNodes[0x803F].BlockIdValue != 0);
                Assert.IsTrue(node.SubNodes[0x805F].BlockIdValue != 0);

                //Check SLBlock
                var slBlock = file.NodeDatabase.GetSLBlock(node.NbtEntry.SubNodeBlockIdValue);
                Assert.AreEqual(3,slBlock.Entries.Count);

                foreach (var slEntry in slBlock.Entries)
                {
                    var bbtEntry = file.NodeDatabase.Blocks[slEntry.BlockIdValue];
                    Assert.AreEqual(2,bbtEntry.ReferenceCount);
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     The value matters because in ascending order it will be assumed that it is an XXBlock.
        /// </remarks>
        [TestMethod]
        public void AddNodeAndSubNodeWithData_Two_Level_Attachment()
        {
            var value1 = new byte[] { 8, 7, 6, 5, 4, 3, 2, 1 };
            var value2 = new byte[] { 8, 7, 6, 5, 4, 3, 2 };
            var value3 = new byte[] { 8, 7, 6, 5, 4, 3 };
            var value4 = new byte[] { 8, 7, 6, 5, 4};
            var value5 = new byte[] { 8, 7, 6, 5};
            var subNodeDataArguments = new NodeCreationArguments();
            subNodeDataArguments.NidTypeDataPairs.Add(new NidTypeDataPair(NidType.NID_TYPE_ATTACHMENT_TABLE, value1));
            subNodeDataArguments.NidTypeDataPairs.Add(new NidTypeDataPair(NidType.NID_TYPE_RECIPIENT_TABLE, value2));
            //subNodeDataArguments.NidTypeDataPairs.Add(new NidTypeDataPair());

            
            using (var stream = new MemoryStream())
            {

                var file = PstFile.CreateBlank(stream);
                Node expectedNode;
                using (var valueStream = new MemoryStream(value3))
                {
                    expectedNode = file.NodeDatabase.AddNodeAndSubnodesWithData(NidType.NID_TYPE_INTERNAL, valueStream, valueStream.Length, subNodeDataArguments);
                    Assert.AreEqual(2, expectedNode.SubNodes.Count);

                    Assert.IsTrue(expectedNode.SubNodes.ContainsKey((uint)SpecialInternalNid.NID_ATTACHMENT_TABLE));
                    Assert.IsTrue(expectedNode.SubNodes.ContainsKey((uint)SpecialInternalNid.NID_RECIPIENT_TABLE));

                    var subNodes = file.NodeDatabase.AddSubnodesToNode(expectedNode, new NodeCreationArguments(new NidTypeDataPair(NidType.NID_TYPE_ATTACHMENT, value4))).ToArray();

                    file.NodeDatabase.AddSubnodesToSubnode(
                        subNodes[0],
                        new NodeCreationArguments(new NidTypeDataPair(NidType.NID_TYPE_LTP, value5)));
                }

                var actualNode = file.NodeDatabase.GetNode(expectedNode.NbtEntry.Nid);
            }
        }

        [TestMethod]
        public void CalculateRequireBTPageLevelsForBlocks()
        {
            Assert.AreEqual(3, BtPagesManager.CalculateRequiredBTPageLevelsForBlocks(
                37547,
                NdbConfiguration.CreateUnicodeNdbConfiguration()));

            Assert.AreEqual(3, BtPagesManager.CalculateRequiredBTPageLevelsForBlocks(
                15188,
                NdbConfiguration.CreateUnicodeNdbConfiguration()));

            Assert.AreEqual(2, BtPagesManager.CalculateRequiredBTPageLevelsForBlocks(
                3922,
                NdbConfiguration.CreateUnicodeNdbConfiguration()));

            Assert.AreEqual(0, BtPagesManager.CalculateRequiredBTPageLevelsForBlocks(
                1,
                NdbConfiguration.CreateUnicodeNdbConfiguration()));
        }

        [TestMethod]
        public void Remove_Node_Write_Read()
        {
            var value1 = new byte[] { 1, 2, 3, 4};
            var value2 = new byte[] { 5, 6, 7, 8};
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                var node1 = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                var node2 = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                

                file.NodeDatabase.SetNodeData(node1, value1);
                file.NodeDatabase.SetNodeData(node2, value2);

                file.Write();

                var readFile = new PstFile(stream);
                readFile.NodeDatabase.RemoveNode(node2.Nid);
                readFile.Write();

                var changedFile = new PstFile(stream);
                Assert.AreEqual(1, changedFile.NodeDatabase.Nodes.Count);
                Assert.AreEqual(1, changedFile.NodeDatabase.Blocks.Count);
                
            }
        }

        [TestMethod]
        public void SetNodeData_XBlock_New_Node()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                file.NodeDatabase.SetNodeData(node,this.CreateXBlockSizeSampleData());

                Assert.AreEqual(1, file.NodeDatabase.NodeReferencesByBlockId.Count);

                Assert.IsTrue(file.NodeDatabase.CreateBlockId(node.BlockIdValue).IsInternal);
            }
        }

        [TestMethod]
        public void Write_Read()
        {
            var value = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
            using (var stream = new MemoryStream())
            {
                var expectedFile = PstFile.CreateBlank(stream);

                var node1 = expectedFile.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                var node2 = expectedFile.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                expectedFile.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_FOLDER);

                expectedFile.NodeDatabase.SetNodeData(node1, value);
                expectedFile.NodeDatabase.SetNodeData(node2, value);
                
                expectedFile.Write();
                
                var actualFile = new PstFile(stream);

                Assert.AreEqual(expectedFile.NodeDatabase.Blocks.Count, actualFile.NodeDatabase.Blocks.Count);
                Assert.AreEqual(expectedFile.NodeDatabase.Nodes.Count, actualFile.NodeDatabase.Nodes.Count);
            }
        }

        [TestMethod]
        public void WriteSingleBlockData_Different()
        {
            var value1 = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
            var value2 = new byte[] { 2, 3, 4, 5, 6, 7, 8, 9 };

            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                
                var entry1 = file.NodeDatabase.WriteSingleBlockData(value1);
                long originalPosition = stream.Position;
                var entry2 = file.NodeDatabase.WriteSingleBlockData(value2);
                Assert.AreEqual(originalPosition + 64, stream.Position);

                Assert.AreEqual(0x8, entry1.BlockReference.BlockIdValue);
                Assert.AreEqual(18432, entry1.BlockReference.Position);
                Assert.AreEqual(0xC, entry2.BlockReference.BlockIdValue);
                Assert.AreEqual(18496, entry2.BlockReference.Position);
                Assert.AreEqual(1, entry1.ReferenceCount);
                Assert.AreEqual(1, entry2.ReferenceCount);

                Assert.AreEqual(18560, stream.Position);
                
                stream.Position = 18432U;

                var reader = new BinaryReader(file.GetDataBlockStream());

                var actualValue1 = reader.ReadBytes(8);
                stream.Position = 18496U;
                var actualValue2 = reader.ReadBytes(8);

                CollectionAssert.AreEqual(value1, actualValue1);
                CollectionAssert.AreEqual(value2, actualValue2);
            }
        }

        [TestMethod]
        public void WriteSingleBlockData_Same()
        {
            var value1 = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };

            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                
                var entry1 = file.NodeDatabase.WriteSingleBlockData(value1);
                
                var entry2 = file.NodeDatabase.WriteSingleBlockData(value1);

                Assert.AreEqual(0x8, entry1.BlockReference.BlockIdValue);
                Assert.AreEqual(18432, entry1.BlockReference.Position);
                Assert.AreEqual(0x8, entry2.BlockReference.BlockIdValue);
                Assert.AreEqual(18432, entry2.BlockReference.Position);
                Assert.AreEqual(64, entry1.AlignedBlockSize);
                Assert.AreEqual(8, entry1.Size);
                //Assert.AreEqual(2, entry1.ReferenceCount);
                //Assert.AreEqual(2, entry2.ReferenceCount);

                stream.Position = 18432U;

                var reader = new BinaryReader(file.GetDataBlockStream());

                var actualValue1 = reader.ReadBytes(8);
                

                CollectionAssert.AreEqual(value1, actualValue1);
                
            }
        }

        [TestMethod]
        public void WriteSingleBlockData_Stream()
        {
            var value1 = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
            var value2 = new byte[] { 2, 3, 4, 5, 6, 7, 8, 9 };

            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                IBBTEntry entry1;
                IBBTEntry entry2;
                using (var valueStream = new MemoryStream(value1))
                {
                    entry1 = file.NodeDatabase.WriteSingleBlockData(valueStream, value1.Length);
                }

                using (var valueStream = new MemoryStream(value2))
                {
                    entry2 = file.NodeDatabase.WriteSingleBlockData(valueStream, value1.Length);
                }

                Assert.AreEqual(0x8, entry1.BlockReference.BlockIdValue);
                Assert.AreEqual(18432U, entry1.BlockReference.Position);
                Assert.AreEqual(0xC, entry2.BlockReference.BlockIdValue);
                Assert.AreEqual(18496U, entry2.BlockReference.Position);

                Assert.AreEqual(18560, stream.Position);

                stream.Position = 18432U;

                var reader = new BinaryReader(file.GetDataBlockStream());

                var actualValue1 = reader.ReadBytes(8);
                stream.Position = 18496U;
                var actualValue2 = reader.ReadBytes(8);

                CollectionAssert.AreEqual(value1, actualValue1);
                CollectionAssert.AreEqual(value2, actualValue2);
            }
        }

        [TestMethod]
        public void WriteXBlockData_Stream_Assert_XBlock_Structure()
        {
            
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                IBBTEntry entry1;

                using (var valueStream = new MemoryStream())
                {
                    var writer = new BinaryWriter(valueStream);
                    for (int i = 0; i < 2050; i++)
                    {
                        
                        writer.Write(i);
                    }

                    entry1 = file.NodeDatabase.WriteBlockData(valueStream, 8200,false);
                }

                Assert.AreEqual(0x12, entry1.BlockReference.BlockIdValue);
                Assert.AreEqual(26688, entry1.BlockReference.Position);

                stream.Position = 26688;

                var reader = new BinaryReader(stream);
                var xBlock = new UnicodeXBlock();
                xBlock.Read(reader);

                Assert.AreEqual(0x01, xBlock.btype);
                Assert.AreEqual(0x01, xBlock.cLevel);
                Assert.AreEqual(2, xBlock.rgbid.Count);
                Assert.AreEqual(2, xBlock.cEnt);
                Assert.AreEqual(8200U, xBlock.lcbTotal);

                using (var chainedBlockStream = new ChainedStream())
                {

                    foreach (long blockId in xBlock.rgbid)
                    {
                        long startBoundary = Convert.ToInt64(file.NodeDatabase.Blocks[blockId].BlockReference.Position);
                        long endBoundary = startBoundary + file.NodeDatabase.Blocks[blockId].Size;
                        chainedBlockStream.Add(new BoundStream(file.GetDataBlockStream(), startBoundary, endBoundary, true));
                    }

                    var actual = new List<int>();

                    var valueReader = new BinaryReader(chainedBlockStream);
                    for (int i = 0; i < 2050; i++)
                    {
                        
                        actual.Add(valueReader.ReadInt32());
                    }

                    Assert.AreEqual(0, actual[0]);
                    Assert.AreEqual(2049, actual[2049]);
                }
                
            }
        }

        [TestMethod]
        public void WriteXBlockData_IEnumerable_Stream_3_should_extend_not_last_blocks_to_maximum_block_size()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                IBBTEntry entry1;

                var blockStream1 = new MemoryStream();
                var blockStream2 = new MemoryStream();
                var blockStream3 = new MemoryStream();
                var writer = new BinaryWriter(blockStream1);
                for (int i = 0; i < 1000; i++)
                {
                    writer.Write(1);
                }

                writer = new BinaryWriter(blockStream2);
                for (int i = 0; i < 1000; i++)
                {
                    writer.Write(2);
                }

                writer = new BinaryWriter(blockStream3);
                for (int i = 0; i < 1000; i++)
                {
                    writer.Write(3);
                }

                var entry = file.NodeDatabase.WriteXBlockData(new Stream[] {blockStream1, blockStream2, blockStream3});
                var xBlock = file.NodeDatabase.GetXBlock(entry.BlockReference.BlockIdValue);
                
                //Assert.AreEqual(24528,xBlock.TotalBytes);
                var referenceDataBlocks = xBlock.ReferenceDataBlocks.ToArray();
                var block1 = file.NodeDatabase.GetBlockEntryByBID(referenceDataBlocks[0]);
                var block2 = file.NodeDatabase.GetBlockEntryByBID(referenceDataBlocks[1]);

                Assert.AreEqual(8176, block1.Value.UnalignedBlockSize);
                Assert.AreEqual(8176, block2.Value.UnalignedBlockSize);

                //TODO Last one shouuld not need to be extended
            }
        }

        /// <summary>
        ///     
        /// </summary>
        [TestMethod]
        [Ignore]
        public void WriteXXBlockData_Stream()
        {
            
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                IBBTEntry entry1;
                //Maximum Capacity of XBlock 8347696
                using (var valueStream = new MemoryStream())
                {
                    var writer = new BinaryWriter(valueStream);
                    for (int i = 0; i < 2086930; i++)
                    {                     
                        writer.Write(i);
                    }

                    entry1 = file.NodeDatabase.WriteBlockData(valueStream, 8347720,false);
                }

                Assert.AreEqual(0x1FF4, entry1.BlockReference.BlockIdValue);
                Assert.AreEqual(16767040, entry1.BlockReference.Position);

                stream.Position = 16767040;

                var reader = new BinaryReader(stream);
                var xxBlock = new UnicodeXXBlock();
                xxBlock.Read(reader);

                Assert.AreEqual(0x01, xxBlock.btype);
                Assert.AreEqual(0x02, xxBlock.cLevel);
                Assert.AreEqual(2, xxBlock.rgbid.Count);
                Assert.AreEqual(2, xxBlock.cEnt);
                Assert.AreEqual(8347720U, xxBlock.lcbTotal);

                using (var chainedBlockStream = new ChainedStream())
                {

                    foreach (long xblockId in xxBlock.rgbid)
                    {
                        
                        var xBlock = new UnicodeXBlock();
                        stream.Position = Convert.ToInt64(file.NodeDatabase.Blocks[xblockId].BlockReference.Position);
                        xBlock.Read(reader);

                        foreach (long blockId in xBlock.rgbid)
                        {
                            long startBoundary = Convert.ToInt64(file.NodeDatabase.Blocks[blockId].BlockReference.Position);
                            long endBoundary = startBoundary + file.NodeDatabase.Blocks[blockId].Size;
                            chainedBlockStream.Add(new BoundStream(stream, startBoundary, endBoundary, true));
                        }
                    }

                    var actual = new List<int>();

                    

                    var fullBuffer = new byte[chainedBlockStream.Length];

                    chainedBlockStream.Read(fullBuffer, 0, Convert.ToInt32(chainedBlockStream.Length));

                    using (var fullReadValueStream = new MemoryStream(fullBuffer))
                    {
                        var valueReader = new BinaryReader(fullReadValueStream);
                        for (int i = 0; i < 2086930; i++)
                        {
                            actual.Add(valueReader.ReadInt32());
                        }
                    }
                    

                    Assert.AreEqual(0, actual[0]);
                    Assert.AreEqual(2086929, actual[2086929]);
                }

            }
        }


        private byte[] CreateXBlockSizeSampleData()
        {
            using (var valueStream = new MemoryStream())
            {
                var writer = new BinaryWriter(valueStream);
                for (int i = 0; i < 2050; i++)
                {

                    writer.Write(i);
                }

                return valueStream.ToArray();
            }
        }

    }
}
