
# Docker Basic Assignment
Docker baisic assignment to learn docker basics, it has two projects which will be deployed using the docker file.

# Projects 
There are two projects one is DockerBasicAssignment and another is DocketBasicAssignmentAdditional one has the products controller which perform curd operations on the products and another one on customers

#Docker file 
Docker file is used to build the docker image it is placed inside the same project folder, docker file restore dependencies, build project and publish the project, Commands used are RUN dotnet restore, RUN dotnet build , RUN dotnet publish.

#Docker commands 
Docker has several commands to perform different actions 
 
 docker build    :- Build the image from the docker file
 docker run      :- Create container and start it
 docker images   :- To get all the docker Images
 docker ps       :- To get all the running containers
 docker ps -a    :- To get all the running and stop containers
 docker push	 :- Push the docker image to docker reporsitory
 docker push	 :- Pull the docker image from docker reporsitory
 docker logs     :- To check container logs
 docker rm       :- Remove the docker container
 docker rmi      :- Delete and untagged the image
 
 
 #Docker Compose
 Docker comopose file is used to run the multiple container in one go, its a yml file in which we pass the docker images and required configuration and on the basis of that docker comopose file pull the images from docker hub, creates container and run it. If the docker image is not present on the docker hub it can build the new image from the docker file for that we need to pass docker file path and docker build context path
 Majorly two commands are used docker compose up to pull the images, create the container and run them, second command is docker compose down it will stop the required containers.