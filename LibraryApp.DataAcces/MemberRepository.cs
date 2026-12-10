using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class MemberRepository : IMemberRepository
    {
        public List<Member> GetAll()
        {
            List<Member> members = new List<Member>();

            string query = @"
                SELECT MemberId, FullName, Email
                FROM Members";

            using (SqlConnection con = DbConnection.CreateConnection())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Member member = new Member();

                            member.MemberId = (int)reader["MemberId"];
                            member.FullName = reader["FullName"].ToString();
                            member.Email = reader["Email"].ToString();

                            members.Add(member);
                        }
                    }
                }
            }

            return members;
        }
    }
}