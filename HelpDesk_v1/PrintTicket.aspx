<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrintTicket.aspx.cs" Inherits="HelpDesk_v1.PrintTicket" %>

<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v21.2, Version=21.2.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>

<%@ Register assembly="DevExpress.Web.ASPxSpellChecker.v21.2, Version=21.2.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxSpellChecker" tagprefix="dx" %>

<!DOCTYPE html>

<html xmlns="">
<head runat="server">
    <title></title>

</head>
<body>

 
    <form id="form1" runat="server">
   

                            <dx:ASPxFormLayout runat="server" ID="formLayout" CssClass="formLayout" Font-Size="Large" Font-Bold="true" Theme="Office365">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Ticket Information" ColCount="2" GroupBoxDecoration="Box" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="10px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" Font-Size="16" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="Ticket NO :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="Ticket_NO" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small"  Font-Bold="true" >
                                                    <Border BorderStyle="None"></Border>
                                                    <BorderBottom BorderStyle="Outset" />
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="State :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                   <dx:ASPxTextBox runat="server" ID="State" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small" Font-Bold="true">
                                                    <Border BorderStyle="None"></Border>
                                                       <BorderBottom BorderStyle="Outset" />
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Created By :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="CreatedBy" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small" Font-Bold="true">
                                                 <Border BorderStyle="None"></Border>
                                                     <BorderBottom BorderStyle="Outset" />
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                        <Paddings PaddingTop="20px"></Paddings>
                                        </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Created On :"  >
                                           <LayoutItemNestedControlCollection>
                                           <dx:LayoutItemNestedControlContainer>
                                           <dx:ASPxTextBox runat="server" ID="CreatedOn" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small" Font-Bold="true">
                                           <Border BorderStyle="None"></Border>
                                                <BorderBottom BorderStyle="Outset" />
                                           </dx:ASPxTextBox>
                                           </dx:LayoutItemNestedControlContainer>
                                           </LayoutItemNestedControlCollection>
                                           <Paddings PaddingTop="20px"></Paddings>
                                           </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Modify By :" >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox runat="server" ID="ModifyBy" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small" Font-Bold="true">
                                <Border BorderStyle="None"></Border>
                                 <BorderBottom BorderStyle="Outset" />
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Modify On:"  >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox runat="server" ID="ModifyOn" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small" Font-Bold="true">
                                <Border BorderStyle="None"></Border>
                                 <BorderBottom BorderStyle="Outset" />
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Requested By :" Paddings-PaddingTop="20px">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox ID="Requestedby" runat="server"  Font-Size="Small" Font-Bold="true"  Border-BorderStyle="None" >
                            <Border BorderStyle="None"></Border>
                        <BorderBottom BorderStyle="Outset" />  
                            </dx:ASPxTextBox>

                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>

                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Business Unit :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox ID="BusinessUnit" runat="server"  Font-Size="Small"  Border-BorderStyle="None" Font-Bold="true" >
                                                 
                                              <Border BorderStyle="None"></Border>
                                            <BorderBottom BorderStyle="Outset" />      
                                                </dx:ASPxTextBox>

                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Department :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox ID="Department" runat="server"  Font-Size="Small"  Border-BorderStyle="None" Font-Bold="true" >
                                            
<Border BorderStyle="None"></Border>
                                          <BorderBottom BorderStyle="Outset" />   
                                                </dx:ASPxTextBox>

                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="To Department :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox ID="ToDepartment" runat="server"  Font-Size="Small"   Border-BorderStyle="None" Font-Bold="true">
<Border BorderStyle="None"></Border>
                                                     <BorderBottom BorderStyle="Outset" />
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Priority :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox ID="Priority" runat="server" Font-Size="Small"  Border-BorderStyle="None" Font-Bold="true">
                                               
<Border BorderStyle="None"></Border>
                                         <BorderBottom BorderStyle="Outset" />       
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Category :" Paddings-PaddingTop="20px">
    <LayoutItemNestedControlCollection>
        <dx:LayoutItemNestedControlContainer>
            <dx:ASPxTextBox ID="ddlCategory" 
                             runat="server" 
                             Font-Size="Small" 
                             AutoPostBack="true" 
                             OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged" Border-BorderStyle="None"   Font-Bold="true">
         
<Border BorderStyle="None"></Border>
          <BorderBottom BorderStyle="Outset" />
            </dx:ASPxTextBox>
        </dx:LayoutItemNestedControlContainer>
    </LayoutItemNestedControlCollection>
    <Paddings PaddingTop="20px"></Paddings>
</dx:LayoutItem>
                                    <dx:LayoutItem Caption="SubCategory :" Paddings-PaddingTop="20px">
    <LayoutItemNestedControlCollection>
        <dx:LayoutItemNestedControlContainer>
            <dx:ASPxTextBox ID="ddlSubCategory" runat="server" Font-Size="Small"   Border-BorderStyle="None" Font-Bold="true">
             
<Border BorderStyle="None"></Border>
              <BorderBottom BorderStyle="Outset" />
            </dx:ASPxTextBox>
        </dx:LayoutItemNestedControlContainer>
    </LayoutItemNestedControlCollection>
    <Paddings PaddingTop="20px"></Paddings>
</dx:LayoutItem>
                                    <dx:LayoutItem Caption="Start Date :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxDateEdit runat="server" ID="StartDate" DateOnError="Null" Font-Size="Small" Enabled="false" EditFormatString="dd/MM/yyyy hh:mm:ss tt" Border-BorderStyle="None" Font-Bold="true">
                                                    <Border BorderStyle="None"></Border>
                                                     <BorderBottom BorderStyle="Outset" />
                                                </dx:ASPxDateEdit>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Due Date :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxDateEdit runat="server" ID="DueDate" DateOnError="Null" Font-Size="Small" Enabled="false"   EditFormatString="dd/MM/yyyy hh:mm:ss tt" Border-BorderStyle="None" Font-Bold="true">
                                                      <Border BorderStyle="None"></Border>
                                                     <BorderBottom BorderStyle="Outset" />
                                                </dx:ASPxDateEdit>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Took Time" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxLabel ID="Days" runat="server" Font-Size="Small" Font-Bold="true">
                                                </dx:ASPxLabel>
                                                <dx:ASPxLabel ID="Hours" runat="server" Font-Size="Small" Font-Bold="true">
                                                </dx:ASPxLabel>
                                                <dx:ASPxLabel ID="Minutes" runat="server" Font-Size="Small" Font-Bold="true">
                                                </dx:ASPxLabel>
                                                <dx:ASPxLabel ID="Seconds" runat="server" Font-Size="Small" Font-Bold="true">
                                                </dx:ASPxLabel>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="AssignTo :"  Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                           <dx:ASPxListBox ID="AssignToListBox" runat="server" Width="100%" Border-BorderStyle="None" Font-Bold="true" ClientInstanceName="AssignToListBoxClient">
<Border BorderStyle="None"></Border>
  <BorderBottom BorderStyle="Outset" />
</dx:ASPxListBox>

                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                 
                                </Items>
                            </dx:LayoutGroup>
                        </Items>
                    </dx:ASPxFormLayout>


              <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout2" CssClass="formLayout" Font-Size="Large" Font-Bold="true"  Theme="Office365">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="" ColCount="1" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="0px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" Font-Size="16" />
                                </GroupBoxStyle>
                                <Items>

                                    <dx:LayoutItem Caption="Subject :" Width="100%" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxLabel runat="server" ID="Subject" Font-Size="Small" Font-Bold="true" >
                                                    <Border BorderStyle="None"></Border>
                                                     <BorderBottom BorderStyle="Outset" />
                                                </dx:ASPxLabel>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>

                                    <dx:LayoutItem Caption="Description :"  Paddings-PaddingTop="20px" >
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                             <%--   <dx:ASPxLabel ID="Description" runat="server"  Font-Size="Small" Enabled="false" Font-Bold="true" Border-BorderStyle="Solid" >
                                                </dx:ASPxLabel>--%>
                                             <dx:ASPxHtmlEditor ID="Description" Width="50%"  runat="server" Font-Size="Medium"  ActiveView="Preview">
    <Settings AllowDesignView="False" AllowHtmlView="False">
    </Settings>
    <SettingsHtmlEditing>
        <PasteFiltering Attributes="class" />
    </SettingsHtmlEditing>
</dx:ASPxHtmlEditor>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Notes :"  Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxLabel ID="Notes" runat="server" Font-Size="Small" Enabled="false" Font-Bold="true"  >
                                                    <Border BorderStyle="None"></Border>
                                                     <BorderBottom BorderStyle="Outset" />
                                                </dx:ASPxLabel>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                </Items>
                            </dx:LayoutGroup>
                        </Items>
                    </dx:ASPxFormLayout>
        <br />
        <br />
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" CssClass="formLayout" Font-Size="Small" Theme="Default">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Attachments " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="10px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" Font-Size="16" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <div class="row">
                                                    <dx:ASPxLabel ID="ErrorLabel" runat="server" Text="" ForeColor="Red" Font-Size="1pc"></dx:ASPxLabel>
                                                    <dx:ASPxLabel ID="SuccessLabel" runat="server" Text="" ForeColor="green" Font-Size="1pc"></dx:ASPxLabel>
                                                </div>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxGridView ID="GridViewFiles" runat="server" Theme="Metropolis">
                                                    <SettingsPopup>
                                                        <FilterControl AutoUpdatePosition="False"></FilterControl>
                                                    </SettingsPopup>
                                                    <Columns>
                                                        <dx:GridViewDataTextColumn FieldName="FileName" Caption="File Name" />
                                                        <dx:GridViewDataTextColumn FieldName="HashFileName" Caption="Hash File Name" />
                                                        <dx:GridViewDataTextColumn FieldName="Extension" Caption="Extension" />
                                                        <dx:GridViewDataTextColumn FieldName="CreatedDate" Caption="Created Date" />
                                                        <dx:GridViewDataHyperLinkColumn Caption="View" FieldName="HashFileName"
                                                            PropertiesHyperLinkEdit-NavigateUrlFormatString="~/Attachments/Ticket/{0}"
                                                            PropertiesHyperLinkEdit-Text="View">
                                                            <PropertiesHyperLinkEdit Text="View" NavigateUrlFormatString="~/Attachments/HelpDesK/Ticket/{0}"></PropertiesHyperLinkEdit>
                                                        </dx:GridViewDataHyperLinkColumn>
                                                    </Columns>
                                                </dx:ASPxGridView>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>

                                </Items>
                            </dx:LayoutGroup>


                     <%--       <dx:LayoutGroup Caption="Conversations " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="10px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" Font-Size="16" />
                                </GroupBoxStyle>
                                <Items>
                          
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                       
<dx:ASPxCardView ID="CardView" ClientInstanceName="cardView" runat="server" KeyFieldName="ID" Font-Size="Small" Width="100%" Theme="BlackGlass" >
    <SettingsBehavior AllowSort="True" />
    <SettingsPager EnableAdaptivity="true" Visible="True" />
    <SettingsSearchPanel Visible="false" />
    <SettingsPopup>
        <FilterControl AutoUpdatePosition="False" />
    </SettingsPopup>
    <SettingsExport ExportSelectedCardsOnly="False" />
    <Columns>
        <dx:CardViewColumn FieldName="Ticket_ID" />
        <dx:CardViewColumn FieldName="Reply_ID" />
        <dx:CardViewColumn FieldName="CreatedBy" Caption="Reply By " />
        <dx:CardViewColumn FieldName="CreatedDate" Caption="Reply Date" SortOrder="Ascending">
            <DataItemTemplate>
                <dx:ASPxLabel runat="server" Text='<%# Eval("CreatedDate", "{0:dd/MM/yyyy hh:mm:ss tt}") %>' />
            </DataItemTemplate>
        </dx:CardViewColumn>
        <dx:CardViewColumn FieldName="Reply" />
    </Columns>
    <CardLayoutProperties>
        <Items>
            <dx:CardViewColumnLayoutItem ColumnName="Reply_ID" />
            <dx:CardViewColumnLayoutItem ColumnName="Ticket_ID" />
            <dx:CardViewColumnLayoutItem ColumnName="CreatedBy" Caption="Reply By" />
            <dx:CardViewColumnLayoutItem ColumnName="CreatedDate" Caption="Reply Date" />
            <dx:CardViewColumnLayoutItem ColumnName="Reply" />
        </Items>
    </CardLayoutProperties>
</dx:ASPxCardView>




                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>

                                </Items>
                            </dx:LayoutGroup>--%>
                        </Items>
                    </dx:ASPxFormLayout>

<dx:ASPxTextBox ID="TicketID" runat="server" Width="170px" Visible="false" ReadOnly="true"></dx:ASPxTextBox>


   

    
            <script type="text/javascript">
                window.onload = function () {
                    window.print();
                }


            </script>



      
    </form>
</body>
</html>
