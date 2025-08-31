using System;
using BinarryAss.EntityFramwork.Repository;
using BinarryAss.RepositoryPattern;


namespace BinarryAss
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //REPOSITORY PATTERN
            BinaryClass binaryClass = new BinaryClass(new Binary());
            //binaryClass.SetUpTable();

            //binaryClass.SetUpImageInsertion();

            //binaryClass.SetUpGetImageById();

            //binaryClass.SetUpDeleteImageById();






            //ENTITY FRAMEWORK
            var familyClass = new FamilyClass(new FamilyCrud());
            //familyClass.SetUpAddFamily();
            //familyClass.SetUpDeleteFamilyById();
            //familyClass.SetUpUpdateFamily();
            //familyClass.SetUpGetFamilyById();
            familyClass.SetUpGetAllFamilies();

        }
    }
}