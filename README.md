# MicroservicePractice

## Setting Up Kubernetes Secrets

Kubernetes Secrets are used to store sensitive information, such as passwords, OAuth tokens, and SSH keys. This guide will help you set up Kubernetes Secrets for your microservices.

### Steps to Create and Use Kubernetes Secrets

1. **Create a Secret**
   - Use the `kubectl create secret` command to create a secret.
   - Example:
     ```bash
     kubectl create secret generic my-secret --from-literal=username=admin --from-literal=password=secretpassword
     ```
     This creates a secret named `my-secret` with two key-value pairs: `username=admin` and `password=secretpassword`.

2. **Verify the Secret**
   - Check if the secret was created successfully:
     ```bash
     kubectl get secrets
     ```
   - To view the details of the secret:
     ```bash
     kubectl describe secret my-secret
     ```

3. **Use the Secret in a Pod**
   - Reference the secret in your pod's YAML file under the `env` or `volumes` section.
   - Example:
     ```yaml
     apiVersion: v1
     kind: Pod
     metadata:
       name: my-pod
     spec:
       containers:
       - name: my-container
         image: my-image
         env:
         - name: USERNAME
           valueFrom:
             secretKeyRef:
               name: my-secret
               key: username
         - name: PASSWORD
           valueFrom:
             secretKeyRef:
               name: my-secret
               key: password
     ```

4. **Decode Secret Values** (Optional)
   - Secret values are base64-encoded. To decode them:
     ```bash
     kubectl get secret my-secret -o jsonpath="{.data.username}" | base64 --decode
     ```

### Best Practices

- Avoid hardcoding sensitive data in your application code.
- Use role-based access control (RBAC) to restrict access to secrets.
- Regularly rotate secrets and update your deployments.
- Use tools like `kubeseal` to encrypt secrets for GitOps workflows.

For more details, refer to the [Kubernetes Secrets Documentation](https://kubernetes.io/docs/concepts/configuration/secret/).
